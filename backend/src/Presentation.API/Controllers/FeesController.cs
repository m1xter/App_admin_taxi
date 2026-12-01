using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoints de las cuotas y cobros.</summary>
[ApiController]
[Route("api/[controller]")]
public class FeesController(IFeeService feeService) : ControllerBase
{
    /// <summary>Lista las cuotas de forma paginada, con filtros opcionales por estado y unidad.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<FeeDto>>> GetPaged(
        [FromQuery] FeeStatus? status,
        [FromQuery] Guid? vehicleId,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        Ok(await feeService.GetPagedAsync(status, vehicleId, page, pageSize, cancellationToken));
}
