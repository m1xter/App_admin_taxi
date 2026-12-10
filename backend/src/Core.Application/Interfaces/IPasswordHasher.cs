namespace Core.Application.Interfaces;

/// <summary>Hash y verificación de contraseñas (PBKDF2).</summary>
public interface IPasswordHasher
{
    /// <summary>Genera un hash PBKDF2 de la contraseña en texto plano.</summary>
    string Hash(string password);

    /// <summary>Compara la contraseña en texto plano con un hash almacenado de forma segura en tiempo constante.</summary>
    bool Verify(string password, string passwordHash);
}
