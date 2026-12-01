using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Presentation.API.Middleware;

/// <summary>
/// Respuestas de error en español para los casos que ASP.NET Core genera por sí mismo
/// (validación de la solicitud y códigos de estado sin cuerpo), para que el frontend
/// reciba siempre mensajes en español en formato RFC 7807.
/// </summary>
public static class SpanishProblemResponses
{
    private const string ProblemJson = "application/problem+json";

    /// <summary>
    /// Respuesta 400 para solicitudes con datos mal formados (JSON inválido, valores no reconocidos, parámetros incorrectos).
    /// Los mensajes originales del framework están en inglés, por lo que se reemplazan por un texto genérico en español.
    /// </summary>
    public static IActionResult InvalidModelState(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => new[] { "El valor proporcionado no es válido." });

        var problem = new ValidationProblemDetails(errors)
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Title = "Datos de entrada inválidos",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Una o más propiedades de la solicitud no son válidas.",
            Instance = context.HttpContext.Request.Path
        };

        return new BadRequestObjectResult(problem) { ContentTypes = { ProblemJson } };
    }

    /// <summary>
    /// Escribe un cuerpo en español para los códigos de error que llegan sin contenido
    /// (ruta inexistente, método no permitido, falta de autenticación o permisos).
    /// </summary>
    public static async Task WriteStatusCodeAsync(StatusCodeContext statusCodeContext)
    {
        var httpContext = statusCodeContext.HttpContext;
        var status = httpContext.Response.StatusCode;

        var problem = new ProblemDetails
        {
            Title = Title(status),
            Status = status,
            Detail = Detail(status),
            Instance = httpContext.Request.Path
        };

        await httpContext.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, ProblemJson);
    }

    private static string Title(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "Solicitud incorrecta",
        StatusCodes.Status401Unauthorized => "No autenticado",
        StatusCodes.Status403Forbidden => "Acceso denegado",
        StatusCodes.Status404NotFound => "Recurso no encontrado",
        StatusCodes.Status405MethodNotAllowed => "Método no permitido",
        StatusCodes.Status409Conflict => "Conflicto",
        StatusCodes.Status415UnsupportedMediaType => "Tipo de contenido no soportado",
        >= 500 => "Error interno del servidor",
        _ => "Error en la solicitud"
    };

    private static string Detail(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "La solicitud no pudo ser procesada.",
        StatusCodes.Status401Unauthorized => "Debe iniciar sesión para acceder a este recurso.",
        StatusCodes.Status403Forbidden => "No tiene permisos para realizar esta operación.",
        StatusCodes.Status404NotFound => "La ruta solicitada no existe.",
        StatusCodes.Status405MethodNotAllowed => "El método HTTP utilizado no está permitido para esta ruta.",
        StatusCodes.Status409Conflict => "La operación entra en conflicto con el estado actual del recurso.",
        StatusCodes.Status415UnsupportedMediaType => "El formato del contenido enviado no es compatible.",
        >= 500 => "Ocurrió un error inesperado. Intente nuevamente más tarde.",
        _ => "No se pudo completar la solicitud."
    };
}
