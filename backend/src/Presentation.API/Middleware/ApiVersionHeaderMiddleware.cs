namespace Presentation.API.Middleware;

/// <summary>
/// Expone la versión de la API en la cabecera <c>X-Api-Version</c> de cada respuesta,
/// leída desde <c>Api:Version</c> o un valor por defecto.
/// </summary>
public class ApiVersionHeaderMiddleware(RequestDelegate next, IConfiguration configuration)
{
    public const string HeaderName = "X-Api-Version";

    /// <summary>Añade la versión de la API a la respuesta y continúa el pipeline.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var version = configuration["Api:Version"] ?? "1.0";

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = version;
            return Task.CompletedTask;
        });

        await next(context);
    }
}
