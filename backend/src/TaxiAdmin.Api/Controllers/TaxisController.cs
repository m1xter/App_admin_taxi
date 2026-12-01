using Microsoft.AspNetCore.Mvc;
using TaxiAdmin.Application.Common.Exceptions;
using TaxiAdmin.Application.Interfaces;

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
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var taxis = await _taxiService.GetAllAsync(cancellationToken);
            return Ok(taxis);
        }
        catch (InfrastructureUnavailableException ex)
        {
            return StatusCode(503, new { error = ex.Message });
        }
    }
}
