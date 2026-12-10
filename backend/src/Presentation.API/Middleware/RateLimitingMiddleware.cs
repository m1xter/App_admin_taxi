using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Presentation.API.Middleware;

/// <summary>
/// Limita la cantidad de solicitudes por dirección IP en una ventana fija en memoria.
/// Usa <see cref="IMemoryCache"/> con expiración por ventana y tamaño acotado para
/// evictar clientes inactivos. En producción conviene un almacén distribuido.
/// </summary>
public class RateLimitingMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<RateLimitingMiddleware> logger)
{
    private const string ProblemJson = "application/problem+json";
    private const string CacheKeyPrefix = "rate-limit:";

    /// <summary>Aplica la cuota por IP y responde 429 si se excede.</summary>
    public async Task InvokeAsync(HttpContext context, IMemoryCache cache)
    {
        var enabled = configuration.GetValue("RateLimiting:Enabled", true);
        if (!enabled)
        {
            await next(context);
            return;
        }

        var permitLimit = configuration.GetValue("RateLimiting:PermitLimit", 120);
        var windowSeconds = configuration.GetValue("RateLimiting:WindowSeconds", 60);
        var windowDuration = TimeSpan.FromSeconds(Math.Max(1, windowSeconds));
        var clientKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var cacheKey = CacheKeyPrefix + clientKey;
        var now = DateTimeOffset.UtcNow;

        var window = cache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = windowDuration;
            entry.Size = 1;
            return new WindowCounter(now);
        })!;

        bool allowed;
        int retryAfterSeconds;
        lock (window)
        {
            if (now - window.WindowStart >= windowDuration)
            {
                window.WindowStart = now;
                window.Count = 0;
            }

            window.Count++;
            allowed = window.Count <= permitLimit;

            var windowEnd = window.WindowStart.Add(windowDuration);
            retryAfterSeconds = Math.Max(1, (int)Math.Ceiling((windowEnd - now).TotalSeconds));

            // Renueva la expiración al final de la ventana actual; al vencer, MemoryCache elimina la entrada.
            var remaining = windowEnd - DateTimeOffset.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                remaining = windowDuration;
            }

            cache.Set(cacheKey, window, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = remaining,
                Size = 1
            });
        }

        if (!allowed)
        {
            logger.LogWarning(
                "Límite de tasa excedido para {ClientKey}: {Count}/{PermitLimit} en {WindowSeconds}s",
                clientKey,
                window.Count,
                permitLimit,
                windowSeconds);

            var problem = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc6585#section-4",
                Title = "Demasiadas solicitudes",
                Status = StatusCodes.Status429TooManyRequests,
                Detail = "Se excedió el límite de solicitudes. Espere un momento e intente de nuevo.",
                Instance = context.Request.Path
            };

            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.RetryAfter = retryAfterSeconds.ToString();
            await context.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, ProblemJson);
            return;
        }

        await next(context);
    }

    private sealed class WindowCounter(DateTimeOffset windowStart)
    {
        public DateTimeOffset WindowStart { get; set; } = windowStart;
        public int Count { get; set; }
    }
}
