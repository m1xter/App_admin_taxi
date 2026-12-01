using Microsoft.AspNetCore.Mvc;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaxisController : ControllerBase
{
    private readonly ITaxiService _taxiService;

    public TaxisController(ITaxiService taxiService)
    {
        _taxiService = taxiService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaxiDto>>> GetAll(
        [FromQuery] TaxiStatus? status,
        CancellationToken cancellationToken)
    {
        var taxis = await _taxiService.GetAllAsync(status, cancellationToken);
        return Ok(taxis);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaxiDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var taxi = await _taxiService.GetByIdAsync(id, cancellationToken);
        return taxi is null ? NotFound() : Ok(taxi);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateTaxiStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _taxiService.UpdateStatusAsync(id, request.Status, cancellationToken);
        return updated ? NoContent() : NotFound();
    }
}
