using Core.Application.DTOs;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

/// <summary>Endpoints de las personas (socios y conductores).</summary>
[ApiController]
[Route("api/[controller]")]
[Tags("People")]
[Authorize]
public class PeopleController(IPersonService personService) : ControllerBase
{
    /// <summary>Lista las personas, opcionalmente filtradas por rol.</summary>
    /// <param name="role">
    /// Filtro opcional: <c>partner</c>, <c>driver</c>, <c>both</c>.
    /// </param>
    /// <param name="cancellationToken">Token de cancelación de la solicitud.</param>
    /// <returns>Listado de personas con datos documentales.</returns>
    /// <response code="200">Listado obtenido correctamente.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PersonDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonDto>>> GetAll(
        [FromQuery] PersonRole? role,
        CancellationToken cancellationToken) =>
        Ok(await personService.GetAllAsync(role, cancellationToken));
}
