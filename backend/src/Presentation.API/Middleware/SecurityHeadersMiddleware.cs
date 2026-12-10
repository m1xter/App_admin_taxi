namespace Presentation.API.Middleware;

/// <summary>
/// Añade cabeceras de seguridad básicas a todas las respuestas para reducir riesgos
/// de clickjacking, sniffing de MIME y filtrado de referrer.
/// </summary>
public class SecurityHeadersMiddleware(RequestDelegate next)
{
    /// <summary>Inyecta cabeceras de seguridad antes de devolver la respuesta.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            headers["X-XSS-Protection"] = "0";
            headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
            return Task.CompletedTask;
        });

        await next(context);
    }
}
