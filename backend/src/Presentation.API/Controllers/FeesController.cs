using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoints de las cuotas y cobros.</summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Fees")]
[Authorize]
public class FeesController(IFeeService feeService) : ControllerBase
{
    /// <summary>Lista las cuotas de forma paginada, con filtros opcionales por estado y unidad.</summary>
    /// <param name="status">
    /// Filtro opcional: <c>pending</c>, <c>paid</c>, <c>overdue</c>, <c>cancelled</c>.
    /// </param>
    /// <param name="vehicleId">Identificador GUID de la unidad (opcional).</param>
    /// <param name="cancellationToken">Token de cancelación de la solicitud.</param>
    /// <param name="page">Número de página (base 1). Por defecto 1.</param>
    /// <param name="pageSize">Tamaño de página. Por defecto 20.</param>
    /// <returns>Página de cuotas con total de registros.</returns>
    /// <response code="200">Página obtenida correctamente.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<FeeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<FeeDto>>> GetPaged(
        [FromQuery] FeeStatus? status,
        [FromQuery] Guid? vehicleId,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        Ok(await feeService.GetPagedAsync(status, vehicleId, page, pageSize, cancellationToken));
}
