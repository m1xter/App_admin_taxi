using System.Diagnostics;

namespace Presentation.API.Middleware;

/// <summary>
/// Registra el inicio y el fin de cada solicitud HTTP con método, ruta, código de
/// estado y duración. Omite el ruido de Swagger en desarrollo si se desea filtrar después.
/// </summary>
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    /// <summary>Mide y registra la solicitud entrante y su resultado.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "/";
        var correlationId = context.Items[CorrelationIdMiddleware.ItemKey] as string ?? "-";

        logger.LogInformation(
            "Solicitud entrante {Method} {Path} CorrelationId={CorrelationId}",
            method,
            path,
            correlationId);

        var stopwatch = Stopwatch.StartNew();
        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation(
                "Solicitud finalizada {Method} {Path} Status={StatusCode} DurationMs={DurationMs} CorrelationId={CorrelationId}",
                method,
                path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                correlationId);
        }
    }
}
