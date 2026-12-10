using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Core.Application.Interfaces;
using Core.Application.Options;
using Core.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Security;

/// <summary>Emite JWT firmados con RS256 y claims mínimos (sub, role, exp).</summary>
public sealed class JwtTokenService : IJwtTokenService, IDisposable
{
    private readonly JwtSettings _settings;
    private readonly IDateTimeProvider _clock;
    private readonly RSA _privateKey;
    private readonly SigningCredentials _credentials;

    public JwtTokenService(IOptions<JwtSettings> options, IDateTimeProvider clock)
    {
        _settings = options.Value;
        _clock = clock;

        var privatePem = NormalizePem(_settings.PrivateKeyPem);
        if (string.IsNullOrWhiteSpace(privatePem))
        {
            throw new InvalidOperationException(
                "JwtSettings:PrivateKeyPem no está configurada. Defina la clave privada RSA por env/user-secrets.");
        }

        _privateKey = RSA.Create();
        _privateKey.ImportFromPem(privatePem);
        _credentials = new SigningCredentials(new RsaSecurityKey(_privateKey), SecurityAlgorithms.RsaSha256);
    }

    /// <inheritdoc />
    public string CreateAccessToken(User user)
    {
        var now = _clock.UtcNow;
        var expires = now.AddMinutes(_settings.ExpirationMinutes <= 0 ? 15 : _settings.ExpirationMinutes);

        // Solo sub + role; exp lo aporta el descriptor. Sin email, hash ni PII.
        var claims = new Claim[]
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: _credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public void Dispose() => _privateKey.Dispose();

    private static string NormalizePem(string? pem) =>
        string.IsNullOrWhiteSpace(pem) ? string.Empty : pem.Replace("\\n", "\n", StringComparison.Ordinal).Trim();
}
