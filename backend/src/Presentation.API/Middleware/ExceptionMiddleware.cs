using System.Text.Json;
using Core.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

/// <summary>
/// Middleware global de manejo de errores. Captura toda excepción no controlada y responde con
/// <c>application/problem+json</c> (RFC 7807) y mensajes en español. Es el único lugar donde se
/// traducen excepciones a respuestas HTTP: los controladores no usan try-catch.
/// </summary>
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    private const string ProblemJson = "application/problem+json";
    private const string BadRequestType = "https://tools.ietf.org/html/rfc9110#section-15.5.1";
    private const string UnauthorizedType = "https://tools.ietf.org/html/rfc9110#section-15.5.2";
    private const string ConflictType = "https://tools.ietf.org/html/rfc9110#section-15.5.10";
    private const string NotFoundType = "https://tools.ietf.org/html/rfc9110#section-15.5.5";
    private const string ServerErrorType = "https://tools.ietf.org/html/rfc9110#section-15.6.1";

    /// <summary>Ejecuta el resto del pipeline y traduce cualquier excepción a una respuesta de error.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        // Si la respuesta ya empezó a enviarse no es posible reescribirla: se deja propagar el error.
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            await WriteProblemAsync(context, exception);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception exception)
    {
        // Correspondencia entre el tipo de excepción y la respuesta HTTP.
        var (status, title, type, detail) = exception switch
        {
            // Otra operación modificó el mismo registro al mismo tiempo: el cliente debe reconsultar y reintentar.
            ConcurrencyConflictException => (
                StatusCodes.Status409Conflict,
                "Conflicto de concurrencia",
                ConflictType,
                exception.Message),

            // Credenciales inválidas en login.
            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "No autorizado",
                UnauthorizedType,
                exception.Message),

            // Violación de una regla de negocio (transición inválida, falta de tasa, cuota ya pagada...).
            InvalidOperationException => (
                StatusCodes.Status400BadRequest,
                "Operación no permitida",
                BadRequestType,
                exception.Message),

            // Dato de entrada inválido detectado por el dominio (monto <= 0, motivo vacío...).
            ArgumentException => (
                StatusCodes.Status400BadRequest,
                "Datos inválidos",
                BadRequestType,
                exception.Message),

            // El recurso no existe o fue dado de baja.
            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                NotFoundType,
                exception.Message),

            // Cualquier otro error: el detalle real solo se registra en el log, nunca se envía al cliente.
            _ => (
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                ServerErrorType,
                "Ocurrió un error inesperado. Intente nuevamente más tarde.")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Error no controlado en {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            logger.LogWarning("Error controlado {ExceptionType}: {Message}", exception.GetType().Name, exception.Message);
        }

        var problem = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.Clear();
        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, ProblemJson);
    }
}
