using System.Security.Cryptography;
using System.Text.Json;
using Core.Application.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Presentation.API.Auth;

/// <summary>Autenticación JWT (RS256) transportada solo en cookie HttpOnly, con ClockSkew cero.</summary>
public static class JwtBearerConfiguration
{
    /// <summary>
    /// Configura Authentication + Authorization validando con la clave pública RSA.
    /// El access token se lee únicamente de la cookie HttpOnly (no se usa el header Authorization).
    /// </summary>
    public static IServiceCollection AddTaxiAdminJwtBearer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                $"Falta la sección '{JwtSettings.SectionName}' en la configuración.");

        var publicPem = NormalizePem(jwt.PublicKeyPem);
        var privatePem = NormalizePem(jwt.PrivateKeyPem);
        if (string.IsNullOrWhiteSpace(publicPem) || string.IsNullOrWhiteSpace(privatePem))
        {
            throw new InvalidOperationException(
                "JwtSettings:PrivateKeyPem y PublicKeyPem deben definirse por variables de entorno o user-secrets " +
                "(no versionar claves en el repositorio).");
        }

        var rsa = RSA.Create();
        rsa.ImportFromPem(publicPem);
        var securityKey = new RsaSecurityKey(rsa);
        var accessCookieName = string.IsNullOrWhiteSpace(jwt.AccessTokenCookieName)
            ? "taxi_access"
            : jwt.AccessTokenCookieName;

        services.AddSingleton<AuthCookieService>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                    NameClaimType = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // El JWT se lee unicamente de la cookie HttpOnly; el header Authorization se ignora.
                        if (context.Request.Cookies.TryGetValue(accessCookieName, out var cookieToken)
                            && !string.IsNullOrWhiteSpace(cookieToken))
                        {
                            context.Token = cookieToken;
                        }
                        else
                        {
                            context.NoResult();
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/problem+json";
                        var problem = new
                        {
                            type = "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                            title = "No autorizado",
                            status = 401,
                            detail = "Se requiere un token JWT válido.",
                            instance = context.Request.Path.Value
                        };
                        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/problem+json";
                        var problem = new
                        {
                            type = "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                            title = "Prohibido",
                            status = 403,
                            detail = "Su rol no tiene permiso para esta operación.",
                            instance = context.Request.Path.Value
                        };
                        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
                    }
                };
            });

        services.AddAuthorization();
        return services;
    }

    private static string NormalizePem(string? pem) =>
        string.IsNullOrWhiteSpace(pem) ? string.Empty : pem.Replace("\\n", "\n", StringComparison.Ordinal).Trim();
}
