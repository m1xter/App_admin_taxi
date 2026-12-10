using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

/// <summary>
/// Limita la cantidad de solicitudes por dirección IP en una ventana deslizante
/// simple en memoria. Pensado para desarrollo y demos; en producción conviene
/// un almacén distribuido.
/// </summary>
public class RateLimitingMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<RateLimitingMiddleware> logger)
{
    private const string ProblemJson = "application/problem+json";
    private static readonly ConcurrentDictionary<string, WindowCounter> Counters = new();

    /// <summary>Aplica la cuota por IP y responde 429 si se excede.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var enabled = configuration.GetValue("RateLimiting:Enabled", true);
        if (!enabled)
        {
            await next(context);
            return;
        }

        var permitLimit = configuration.GetValue("RateLimiting:PermitLimit", 120);
        var windowSeconds = configuration.GetValue("RateLimiting:WindowSeconds", 60);
        var clientKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var now = DateTimeOffset.UtcNow;
        var window = Counters.GetOrAdd(clientKey, _ => new WindowCounter(now));

        bool allowed;
        int retryAfterSeconds;
        lock (window)
        {
            if (now - window.WindowStart >= TimeSpan.FromSeconds(windowSeconds))
            {
                window.WindowStart = now;
                window.Count = 0;
            }

            window.Count++;
            allowed = window.Count <= permitLimit;
            retryAfterSeconds = Math.Max(
                1,
                (int)Math.Ceiling((window.WindowStart.AddSeconds(windowSeconds) - now).TotalSeconds));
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
