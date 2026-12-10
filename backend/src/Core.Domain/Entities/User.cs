using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Cuenta de acceso al panel administrativo. No es una persona de la línea (socio/conductor);
/// solo autentica y autoriza contra la API.
/// </summary>
public class User : BaseEntity
{
    private User()
    {
    }

    /// <summary>Correo electrónico de acceso. Es único.</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>Hash Argon2id de la contraseña. Nunca se expone en DTOs ni en claims JWT.</summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>Rol de sistema para RBAC (Admin o Employee).</summary>
    public SystemRole Role { get; private set; }

    /// <summary>Intentos fallidos consecutivos de login.</summary>
    public int FailedLoginAttempts { get; private set; }

    /// <summary>Fin del bloqueo temporal por fuerza bruta; nulo si no está bloqueado.</summary>
    public DateTime? LockoutEndUtc { get; private set; }

    /// <summary>
    /// Crea un usuario de sistema con email, hash de contraseña y rol.
    /// </summary>
    /// <exception cref="ArgumentException">Si email o passwordHash están vacíos.</exception>
    public static User Create(string email, string passwordHash, SystemRole role)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El correo electrónico es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("El hash de la contraseña es obligatorio.");
        }

        return new User
        {
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role
        };
    }

    /// <summary>Indica si la cuenta está bloqueada en el instante UTC indicado.</summary>
    public bool IsLockedOut(DateTime utcNow) =>
        LockoutEndUtc is { } end && end > utcNow;

    /// <summary>
    /// Registra un intento fallido. Tras <paramref name="maxFailedAttempts"/> bloquea
    /// la cuenta durante <paramref name="lockoutDuration"/>.
    /// </summary>
    public void RegisterFailedLogin(int maxFailedAttempts, TimeSpan lockoutDuration, DateTime utcNow)
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= maxFailedAttempts)
        {
            LockoutEndUtc = utcNow.Add(lockoutDuration);
            FailedLoginAttempts = 0;
        }
    }

    /// <summary>Limpia intentos fallidos y cualquier bloqueo tras un login correcto.</summary>
    public void RegisterSuccessfulLogin()
    {
        FailedLoginAttempts = 0;
        LockoutEndUtc = null;
    }
}
