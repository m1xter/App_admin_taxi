using Core.Domain.Entities;

namespace Core.Application.Interfaces;

/// <summary>Emisión de JWT firmados (RS256) con claims mínimos.</summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Genera un access token con claims <c>sub</c>, <c>role</c> y <c>exp</c>.
    /// No incluye datos privados ni el hash de contraseña.
    /// </summary>
    string CreateAccessToken(User user);
}
