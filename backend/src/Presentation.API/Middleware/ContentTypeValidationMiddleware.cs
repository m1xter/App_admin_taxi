using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

/// <summary>
/// Exige <c>application/json</c> en solicitudes con cuerpo (POST, PUT, PATCH)
/// cuando el cliente envía contenido. Responde 415 con problem+json en español.
/// </summary>
public class ContentTypeValidationMiddleware(RequestDelegate next)
{
    private const string ProblemJson = "application/problem+json";
    private static readonly HashSet<string> MethodsWithBody = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch
    };

    /// <summary>Valida el Content-Type de la solicitud cuando hay cuerpo.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        if (MethodsWithBody.Contains(context.Request.Method)
            && context.Request.ContentLength is > 0
            && !HasJsonContentType(context.Request.ContentType))
        {
            var problem = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.16",
                Title = "Tipo de contenido no soportado",
                Status = StatusCodes.Status415UnsupportedMediaType,
                Detail = "Las solicitudes con cuerpo deben usar Content-Type: application/json.",
                Instance = context.Request.Path
            };

            context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
            await context.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, ProblemJson);
            return;
        }

        await next(context);
    }

    private static bool HasJsonContentType(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
        {
            return false;
        }

        return contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase)
            || contentType.StartsWith("application/*+json", StringComparison.OrdinalIgnoreCase);
    }
}
