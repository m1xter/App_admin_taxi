using System.Security.Cryptography;
using System.Text;
using Core.Application.Interfaces;

namespace Infrastructure.Security;

/// <summary>Genera refresh tokens opacos y su hash SHA-256 para persistencia.</summary>
public sealed class RefreshTokenGenerator : IRefreshTokenGenerator
{
    /// <inheritdoc />
    public (string PlainToken, string TokenHash) Create()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var plain = Convert.ToBase64String(bytes);
        return (plain, Hash(plain));
    }

    /// <inheritdoc />
    public string Hash(string plainToken)
    {
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(plainToken));
        return Convert.ToBase64String(digest);
    }
}
