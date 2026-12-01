using Microsoft.AspNetCore.Mvc;
using TaxiAdmin.Application.DTOs;
using TaxiAdmin.Application.Interfaces;

namespace TaxiAdmin.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriversController : ControllerBase
{
    private readonly IDriverService _driverService;

    public DriversController(IDriverService driverService)
    {
        _driverService = driverService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DriverDto>>> GetAll(
        [FromQuery] bool onlyActive,
        CancellationToken cancellationToken)
    {
        var drivers = await _driverService.GetAllAsync(onlyActive, cancellationToken);
        return Ok(drivers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DriverDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var driver = await _driverService.GetByIdAsync(id, cancellationToken);
        return driver is null ? NotFound() : Ok(driver);
    }
}
