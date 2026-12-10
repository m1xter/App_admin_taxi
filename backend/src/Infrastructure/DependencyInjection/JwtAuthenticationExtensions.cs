using Core.Application.Interfaces;
using Core.Application.Options;
using Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

/// <summary>Registro de servicios de emisión JWT, refresh y hash Argon2id.</summary>
public static class JwtAuthenticationExtensions
{
    /// <summary>Registra JwtSettings, lockout, emisor RS256, refresh y hasher Argon2id.</summary>
    public static IServiceCollection AddJwtInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<AuthLockoutSettings>(configuration.GetSection(AuthLockoutSettings.SectionName));
        services.AddSingleton<IPasswordHasher, Argon2PasswordHasher>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        return services;
    }
}
