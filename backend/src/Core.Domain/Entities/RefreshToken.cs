using Core.Domain.Common;

namespace Core.Domain.Entities;

/// <summary>
/// Refresh token persistido (solo el hash). Permite rotación y revocación.
/// El valor en claro solo viaja en cookie HttpOnly.
/// </summary>
public class RefreshToken : BaseEntity
{
    private RefreshToken()
    {
    }

    /// <summary>Usuario dueño del token.</summary>
    public Guid UserId { get; private set; }

    /// <summary>SHA-256 del token en claro (Base64).</summary>
    public string TokenHash { get; private set; } = string.Empty;

    /// <summary>Expiración UTC del refresh.</summary>
    public DateTime ExpiresAtUtc { get; private set; }

    /// <summary>Momento de revocación; nulo si sigue activo.</summary>
    public DateTime? RevokedAtUtc { get; private set; }

    /// <summary>Hash del token que reemplazó a este (rotación).</summary>
    public string? ReplacedByTokenHash { get; private set; }

    /// <summary>Navegación al usuario.</summary>
    public User? User { get; private set; }

    public bool IsActive(DateTime utcNow) =>
        RevokedAtUtc is null && ExpiresAtUtc > utcNow;

    public static RefreshToken Create(Guid userId, string tokenHash, DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("El usuario es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ArgumentException("El hash del refresh token es obligatorio.");
        }

        return new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAtUtc = expiresAtUtc
        };
    }

    public void Revoke(DateTime utcNow, string? replacedByTokenHash = null)
    {
        RevokedAtUtc = utcNow;
        ReplacedByTokenHash = replacedByTokenHash;
    }
}
