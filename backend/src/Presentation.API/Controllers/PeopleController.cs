using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoints de las personas (socios y conductores).</summary>
[ApiController]
[Route("api/[controller]")]
public class PeopleController(IPersonService personService) : ControllerBase
{
    /// <summary>Lista las personas, opcionalmente filtradas por rol.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PersonDto>>> GetAll(
        [FromQuery] PersonRole? role,
        CancellationToken cancellationToken) =>
        Ok(await personService.GetAllAsync(role, cancellationToken));
}
