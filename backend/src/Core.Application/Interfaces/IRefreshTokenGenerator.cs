namespace Core.Application.Interfaces;

/// <summary>Generación y hash de refresh tokens opacos.</summary>
public interface IRefreshTokenGenerator
{
    /// <summary>Crea un token en claro y su hash SHA-256 para guardar en BD.</summary>
    (string PlainToken, string TokenHash) Create();

    /// <summary>Calcula el hash SHA-256 (Base64) de un token en claro.</summary>
    string Hash(string plainToken);
}
