using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

/// <summary>
/// Bloquea el tráfico de la API cuando <c>Maintenance:Enabled</c> es verdadero,
/// salvo las rutas de salud. Responde 503 con problem+json en español.
/// </summary>
public class MaintenanceModeMiddleware(RequestDelegate next, IConfiguration configuration)
{
    private const string ProblemJson = "application/problem+json";

    /// <summary>Rechaza solicitudes si el modo mantenimiento está activo.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var enabled = configuration.GetValue("Maintenance:Enabled", false);
        if (!enabled)
        {
            await next(context);
            return;
        }

        var path = context.Request.Path.Value ?? string.Empty;
        if (path.StartsWith("/api/health", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        var message = configuration["Maintenance:Message"]
            ?? "La API está en mantenimiento. Intente nuevamente más tarde.";

        var problem = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.6.4",
            Title = "Servicio en mantenimiento",
            Status = StatusCodes.Status503ServiceUnavailable,
            Detail = message,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        context.Response.Headers.RetryAfter = configuration["Maintenance:RetryAfterSeconds"] ?? "60";
        await context.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, ProblemJson);
    }
}
