using System.Security.Cryptography;
using System.Text;
using Core.Application.Interfaces;
using Konscious.Security.Cryptography;

namespace Infrastructure.Security;

/// <summary>
/// Hash Argon2id. Formato:
/// <c>argon2id$v=19$m=65536,t=3,p=1$saltBase64$hashBase64</c>.
/// </summary>
public sealed class Argon2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int MemorySizeKb = 65536;
    private const int Iterations = 3;
    private const int DegreeOfParallelism = 1;
    private const string Prefix = "argon2id$v=19$m=65536,t=3,p=1$";

    /// <inheritdoc />
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Derive(password, salt);
        return $"{Prefix}{Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    /// <inheritdoc />
    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        if (!passwordHash.StartsWith(Prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var rest = passwordHash[Prefix.Length..];
        var parts = rest.Split('$', 2);
        if (parts.Length != 2)
        {
            return false;
        }

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[0]);
            expected = Convert.FromBase64String(parts[1]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Derive(password, salt);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static byte[] Derive(string password, byte[] salt)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password));
        argon2.Salt = salt;
        argon2.DegreeOfParallelism = DegreeOfParallelism;
        argon2.MemorySize = MemorySizeKb;
        argon2.Iterations = Iterations;
        return argon2.GetBytes(HashSize);
    }
}
