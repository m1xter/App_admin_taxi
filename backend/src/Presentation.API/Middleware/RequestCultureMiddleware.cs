using System.Globalization;

namespace Presentation.API.Middleware;

/// <summary>
/// Fija la cultura de la solicitud a español (Venezuela) para que formatos de fecha,
/// número y mensajes del runtime sean coherentes con el resto de la API.
/// </summary>
public class RequestCultureMiddleware(RequestDelegate next)
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-VE");

    /// <summary>Aplica la cultura actual y de interfaz, luego continúa el pipeline.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        CultureInfo.CurrentCulture = Culture;
        CultureInfo.CurrentUICulture = Culture;
        await next(context);
    }
}
