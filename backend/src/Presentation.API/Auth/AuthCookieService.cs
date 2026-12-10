using Core.Application.DTOs;
using Core.Application.Options;
using Microsoft.Extensions.Options;

namespace Presentation.API.Auth;

/// <summary>Emite y limpia cookies HttpOnly de access/refresh.</summary>
public sealed class AuthCookieService(IOptions<JwtSettings> jwtOptions, IHostEnvironment environment)
{
    /// <summary>Fija cookies Secure + HttpOnly + SameSite=Strict con el par de tokens.</summary>
    public void SetAuthCookies(HttpResponse response, AuthTokenPair tokens)
    {
        var jwt = jwtOptions.Value;
        var secure = !environment.IsDevelopment();

        response.Cookies.Append(
            jwt.AccessTokenCookieName,
            tokens.AccessToken,
            BuildOptions(tokens.AccessTokenExpiresAtUtc, secure));

        response.Cookies.Append(
            jwt.RefreshTokenCookieName,
            tokens.RefreshToken,
            BuildOptions(tokens.RefreshTokenExpiresAtUtc, secure));
    }

    /// <summary>Elimina las cookies de autenticación.</summary>
    public void ClearAuthCookies(HttpResponse response)
    {
        var jwt = jwtOptions.Value;
        var secure = !environment.IsDevelopment();
        var expired = DateTimeOffset.UtcNow.AddDays(-1);

        response.Cookies.Append(jwt.AccessTokenCookieName, string.Empty, BuildOptions(expired.UtcDateTime, secure));
        response.Cookies.Append(jwt.RefreshTokenCookieName, string.Empty, BuildOptions(expired.UtcDateTime, secure));
    }

    /// <summary>Lee el refresh token desde la cookie.</summary>
    public string? GetRefreshToken(HttpRequest request) =>
        request.Cookies.TryGetValue(jwtOptions.Value.RefreshTokenCookieName, out var value)
            ? value
            : null;

    private static CookieOptions BuildOptions(DateTime expiresUtc, bool secure) => new()
    {
        HttpOnly = true,
        Secure = secure,
        SameSite = SameSiteMode.Strict,
        Expires = new DateTimeOffset(DateTime.SpecifyKind(expiresUtc, DateTimeKind.Utc)),
        Path = "/",
        IsEssential = true
    };
}
