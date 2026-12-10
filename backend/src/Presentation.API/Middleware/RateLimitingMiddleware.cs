using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Presentation.API.Middleware;

/// <summary>
/// Limita solicitudes por IP. Aplica una cuota más estricta a <c>POST /api/auth/login</c>
/// para mitigar fuerza bruta.
/// </summary>
public class RateLimitingMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<RateLimitingMiddleware> logger)
{
    private const string ProblemJson = "application/problem+json";
    private const string CacheKeyPrefix = "rate-limit:";
    private const string LoginCacheKeyPrefix = "rate-limit-login:";

    /// <summary>Aplica la cuota por IP y responde 429 si se excede.</summary>
    public async Task InvokeAsync(HttpContext context, IMemoryCache cache)
    {
        var enabled = configuration.GetValue("RateLimiting:Enabled", true);
        if (!enabled)
        {
            await next(context);
            return;
        }

        var clientKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var isLogin = HttpMethods.IsPost(context.Request.Method)
            && context.Request.Path.StartsWithSegments("/api/auth/login", StringComparison.OrdinalIgnoreCase);

        var permitLimit = isLogin
            ? configuration.GetValue("RateLimiting:LoginPermitLimit", 10)
            : configuration.GetValue("RateLimiting:PermitLimit", 120);
        var windowSeconds = isLogin
            ? configuration.GetValue("RateLimiting:LoginWindowSeconds", 60)
            : configuration.GetValue("RateLimiting:WindowSeconds", 60);

        var windowDuration = TimeSpan.FromSeconds(Math.Max(1, windowSeconds));
        var cacheKey = (isLogin ? LoginCacheKeyPrefix : CacheKeyPrefix) + clientKey;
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
                "Límite de tasa excedido ({Scope}) para {ClientKey}: {Count}/{PermitLimit} en {WindowSeconds}s",
                isLogin ? "login" : "global",
                clientKey,
                window.Count,
                permitLimit,
                windowSeconds);

            var problem = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc6585#section-4",
                Title = "Demasiadas solicitudes",
                Status = StatusCodes.Status429TooManyRequests,
                Detail = isLogin
                    ? "Demasiados intentos de inicio de sesión. Espere un momento e intente de nuevo."
                    : "Se excedió el límite de solicitudes. Espere un momento e intente de nuevo.",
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
