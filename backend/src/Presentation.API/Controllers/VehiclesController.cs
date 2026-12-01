using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoints de las unidades vehiculares. Los errores los traduce el middleware global.</summary>
[ApiController]
[Route("api/[controller]")]
public class VehiclesController(IVehicleService vehicleService) : ControllerBase
{
    /// <summary>Lista las unidades, opcionalmente filtradas por estado operativo.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VehicleDto>>> GetAll(
        [FromQuery] OperationalStatus? status,
        CancellationToken cancellationToken) =>
        Ok(await vehicleService.GetAllAsync(status, cancellationToken));

    /// <summary>Obtiene una unidad por su identificador; responde 404 si no existe.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await vehicleService.GetByIdAsync(id, cancellationToken));

    /// <summary>
    /// Cambia el estado operativo de una unidad. Responde 400 si la transición viola una regla de negocio
    /// y 404 si la unidad no existe.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeVehicleStatusRequest request,
        CancellationToken cancellationToken)
    {
        await vehicleService.ChangeStatusAsync(id, request.Status, request.Reason, cancellationToken);
        return NoContent();
    }
}
