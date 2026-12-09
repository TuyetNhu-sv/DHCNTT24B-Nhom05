namespace CafeHub.Application.Common.Interfaces;

/// <summary>
/// Creates and hashes the opaque token that proves ownership of a table session. The token is
/// deterministic for a (table, opened-at) pair so a second guest scanning the same QR receives
/// the same token while only its hash is stored. Production must configure
/// <c>Sessions:TokenSecret</c>; otherwise each process generates an ephemeral key.
/// </summary>
public interface ITableSessionTokenGenerator
{
    string CreateToken(Guid tableId, DateTimeOffset openedAtUtc);

    string Hash(string token);
}
