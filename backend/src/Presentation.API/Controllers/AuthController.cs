using Core.Application.DTOs;
using Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.API.Auth;

namespace Presentation.API.Controllers;

/// <summary>Autenticación: login, refresh y logout con cookies HttpOnly.</summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Auth")]
public class AuthController(IAuthService authService, AuthCookieService cookies) : ControllerBase
{
    /// <summary>
    /// Valida credenciales (Argon2id + lockout) y fija cookies HttpOnly de access/refresh.
    /// El cuerpo solo devuelve el rol y la expiración del access token.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var session = await authService.LoginAsync(request, cancellationToken);
        cookies.SetAuthCookies(Response, session.Tokens);
        return Ok(session.Response);
    }

    /// <summary>Rota el refresh token (cookie) y emite un nuevo par access/refresh.</summary>
    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Refresh(CancellationToken cancellationToken)
    {
        var refresh = cookies.GetRefreshToken(Request);
        var session = await authService.RefreshAsync(refresh ?? string.Empty, cancellationToken);
        cookies.SetAuthCookies(Response, session.Tokens);
        return Ok(session.Response);
    }

    /// <summary>Revoca el refresh actual y limpia las cookies de sesión.</summary>
    [AllowAnonymous]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await authService.LogoutAsync(cookies.GetRefreshToken(Request), cancellationToken);
        cookies.ClearAuthCookies(Response);
        return NoContent();
    }
}
