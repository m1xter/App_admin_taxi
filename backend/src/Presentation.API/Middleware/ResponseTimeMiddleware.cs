using System.Diagnostics;

namespace Presentation.API.Middleware;

/// <summary>
/// Mide el tiempo de procesamiento de la solicitud y lo expone en la cabecera
/// <c>X-Response-Time-Ms</c> para diagnóstico desde el cliente o herramientas de monitoreo.
/// </summary>
public class ResponseTimeMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Response-Time-Ms";

    /// <summary>Cronometra el pipeline y escribe la duración en la respuesta.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            context.Response.Headers[HeaderName] = stopwatch.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        await next(context);
    }
}
