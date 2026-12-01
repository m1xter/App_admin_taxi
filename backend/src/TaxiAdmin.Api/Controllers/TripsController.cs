using Microsoft.AspNetCore.Mvc;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Domain.Enums;

namespace TaxiAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController : ControllerBase
{
    private readonly ITripService _tripService;

    public TripsController(ITripService tripService)
    {
        _tripService = tripService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TripDto>>> GetPaged(
        [FromQuery] TripStatus? status,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var trips = await _tripService.GetPagedAsync(status, page, pageSize, cancellationToken);
        return Ok(trips);
    }
}
