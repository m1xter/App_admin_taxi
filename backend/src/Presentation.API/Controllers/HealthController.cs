using Core.Application.DTOs;
using Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoint de salud, usado por el healthcheck de Docker y por el frontend.</summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Health")]
[AllowAnonymous]
public class HealthController(IHealthService healthService) : ControllerBase
{
    /// <summary>Devuelve el estado de la API y de la conexión con la base de datos.</summary>
    /// <param name="cancellationToken">Token de cancelación de la solicitud.</param>
    /// <returns>Estado del servicio, framework y base de datos.</returns>
    /// <response code="200">API respondiendo; <c>database</c> indica si PostgreSQL está disponible.</response>
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HealthStatusDto>> Get(CancellationToken cancellationToken) =>
        Ok(await healthService.GetStatusAsync(cancellationToken));
}
