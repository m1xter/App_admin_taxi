using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoints de las unidades vehiculares. Los errores los traduce el middleware global.</summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Vehicles")]
[Authorize]
public class VehiclesController(IVehicleService vehicleService) : ControllerBase
{
    /// <summary>Lista las unidades, opcionalmente filtradas por estado operativo.</summary>
    /// <param name="status">
    /// Filtro opcional: <c>active</c>, <c>underMaintenance</c>, <c>suspended</c>, <c>outOfService</c>.
    /// </param>
    /// <param name="cancellationToken">Token de cancelación de la solicitud.</param>
    /// <returns>Lista de unidades con propietario.</returns>
    /// <response code="200">Listado obtenido correctamente.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VehicleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<VehicleDto>>> GetAll(
        [FromQuery] OperationalStatus? status,
        CancellationToken cancellationToken) =>
        Ok(await vehicleService.GetAllAsync(status, cancellationToken));

    /// <summary>Obtiene una unidad por su identificador.</summary>
    /// <param name="id">Identificador GUID de la unidad.</param>
    /// <param name="cancellationToken">Token de cancelación de la solicitud.</param>
    /// <returns>Detalle de la unidad.</returns>
    /// <response code="200">Unidad encontrada.</response>
    /// <response code="404">No existe una unidad con ese identificador.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VehicleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehicleDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await vehicleService.GetByIdAsync(id, cancellationToken));

    /// <summary>
    /// Cambia el estado operativo de una unidad. Las transiciones se validan en el dominio
    /// (seguro, deudas, estados terminales, etc.).
    /// </summary>
    /// <param name="id">Identificador GUID de la unidad.</param>
    /// <param name="request">Estado destino y motivo (obligatorio para suspendido / fuera de servicio).</param>
    /// <param name="cancellationToken">Token de cancelación de la solicitud.</param>
    /// <response code="204">Estado actualizado.</response>
    /// <response code="400">Transición inválida o motivo requerido ausente.</response>
    /// <response code="404">La unidad no existe.</response>
    /// <response code="409">Otra operación modificó el mismo registro al mismo tiempo.</response>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeVehicleStatusRequest request,
        CancellationToken cancellationToken)
    {
        await vehicleService.ChangeStatusAsync(id, request.Status, request.Reason, cancellationToken);
        return NoContent();
    }
}
