namespace Presentation.API.Middleware;

/// <summary>
/// Asigna un identificador de correlación a cada solicitud. Reutiliza el valor de
/// <c>X-Correlation-Id</c> si el cliente lo envía; si no, genera uno nuevo y lo
/// expone en la respuesta para facilitar el seguimiento en logs.
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next, ILoggerFactory loggerFactory)
{
    public const string HeaderName = "X-Correlation-Id";
    public const string ItemKey = "CorrelationId";

    /// <summary>Propaga o crea el identificador de correlación y continúa el pipeline.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        context.Items[ItemKey] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (loggerFactory.CreateLogger("Correlation")
                   .BeginScope(new Dictionary<string, object> { [ItemKey] = correlationId }))
        {
            await next(context);
        }
    }
}
