namespace Core.Application.Options;

/// <summary>Configuración de emisión y validación JWT (RS256) + cookies de sesión.</summary>
public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    /// <summary>Emisor del token (claim iss).</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Audiencia esperada (claim aud).</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Vida útil del access token en minutos.</summary>
    public int ExpirationMinutes { get; set; } = 15;

    /// <summary>Vida útil del refresh token en días.</summary>
    public int RefreshExpirationDays { get; set; } = 7;

    /// <summary>Nombre de la cookie del access token.</summary>
    public string AccessTokenCookieName { get; set; } = "taxi_access";

    /// <summary>Nombre de la cookie del refresh token.</summary>
    public string RefreshTokenCookieName { get; set; } = "taxi_refresh";

    /// <summary>Clave privada RSA en formato PEM (firmar). Preferir env/user-secrets.</summary>
    public string PrivateKeyPem { get; set; } = string.Empty;

    /// <summary>Clave pública RSA en formato PEM (validar). Preferir env/user-secrets.</summary>
    public string PublicKeyPem { get; set; } = string.Empty;
}

/// <summary>Política de bloqueo por intentos fallidos de login.</summary>
public sealed class AuthLockoutSettings
{
    public const string SectionName = "AuthLockout";

    /// <summary>Intentos fallidos antes de bloquear la cuenta.</summary>
    public int MaxFailedAttempts { get; set; } = 5;

    /// <summary>Duración del bloqueo en minutos.</summary>
    public int LockoutMinutes { get; set; } = 15;
}
