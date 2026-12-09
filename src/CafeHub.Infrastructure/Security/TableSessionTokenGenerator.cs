using System.Security.Cryptography;
using System.Text;
using CafeHub.Application.Common.Interfaces;

namespace CafeHub.Infrastructure.Security;

/// <summary>
/// HMAC-based session token. The token is derived from the table id and the session opening
/// time, so every guest scanning the same QR receives the same token while the database only
/// stores its SHA-256 hash. Configure <c>Sessions:TokenSecret</c> in production; when it is
/// absent a random per-process key is used and existing tokens are rotated on the next scan.
/// </summary>
public sealed class TableSessionTokenGenerator : ITableSessionTokenGenerator
{
    private readonly byte[] _key;

    public TableSessionTokenGenerator(string secret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        _key = SHA256.HashData(Encoding.UTF8.GetBytes(secret));
    }

    public string CreateToken(Guid tableId, DateTimeOffset openedAtUtc)
    {
        var payload = Encoding.UTF8.GetBytes($"{tableId:N}:{openedAtUtc.UtcTicks}");
        var signature = HMACSHA256.HashData(_key, payload);

        return Convert.ToBase64String(signature)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public string Hash(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
