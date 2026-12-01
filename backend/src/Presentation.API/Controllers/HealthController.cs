using Core.Application.DTOs;
using Core.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoint de salud, usado por el healthcheck de Docker y por el frontend.</summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController(IHealthService healthService) : ControllerBase
{
    /// <summary>Devuelve el estado de la API y de la conexión con la base de datos.</summary>
    [HttpGet]
    public async Task<ActionResult<HealthStatusDto>> Get(CancellationToken cancellationToken) =>
        Ok(await healthService.GetStatusAsync(cancellationToken));
}
