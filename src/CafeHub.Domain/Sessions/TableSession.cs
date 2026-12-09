using CafeHub.Domain.Common;

namespace CafeHub.Domain.Sessions;

/// <summary>
/// A guest session opened when a table's QR code is scanned. The raw session token is never
/// stored: only its SHA-256 hash is persisted and presented by guests via a header.
/// </summary>
public sealed class TableSession : AggregateRoot
{
    /// <summary>
    /// Default from spec Q-03: an open session with no activity is considered stale after
    /// 45 minutes so a table does not stay "occupied" after a guest only browsed the menu.
    /// </summary>
    public static readonly TimeSpan IdleTimeout = TimeSpan.FromMinutes(45);

    private TableSession()
    {
        SessionTokenHash = null!;
    }

    private TableSession(Guid tableId, string sessionTokenHash, DateTimeOffset openedAtUtc)
    {
        if (tableId == Guid.Empty)
        {
            throw new DomainException("A table session must belong to a table.");
        }

        if (string.IsNullOrWhiteSpace(sessionTokenHash))
        {
            throw new DomainException("A table session requires a token hash.");
        }

        TableId = tableId;
        SessionTokenHash = sessionTokenHash.Trim();
        Status = TableSessionStatus.Open;
        OpenedAtUtc = openedAtUtc.ToUniversalTime();
    }

    public Guid TableId { get; private set; }

    public string SessionTokenHash { get; private set; }

    public TableSessionStatus Status { get; private set; }

    public DateTimeOffset OpenedAtUtc { get; private set; }

    public DateTimeOffset? ClosedAtUtc { get; private set; }

    /// <summary>PostgreSQL <c>xmin</c> concurrency token.</summary>
    public uint RowVersion { get; private set; }

    public bool IsOpen => Status == TableSessionStatus.Open;

    public DateTimeOffset ExpiresAtUtc => OpenedAtUtc.Add(IdleTimeout);

    public static TableSession Open(Guid tableId, string sessionTokenHash, DateTimeOffset openedAtUtc) =>
        new(tableId, sessionTokenHash, openedAtUtc);

    public bool IsExpired(DateTimeOffset nowUtc) => IsOpen && nowUtc.ToUniversalTime() >= ExpiresAtUtc;

    /// <summary>Closes the session. Closing an already closed session is a no-op.</summary>
    public void Close(DateTimeOffset closedAtUtc)
    {
        if (!IsOpen)
        {
            return;
        }

        Status = TableSessionStatus.Closed;
        ClosedAtUtc = closedAtUtc.ToUniversalTime();
    }

    /// <summary>
    /// Replaces the stored hash after the server key changed. The previous guest token stops
    /// working; the caller returns the newly derived token to the device that triggered this.
    /// </summary>
    public void RotateTokenHash(string sessionTokenHash)
    {
        if (!IsOpen)
        {
            throw new DomainException("Only an open session can rotate its token.");
        }

        if (string.IsNullOrWhiteSpace(sessionTokenHash))
        {
            throw new DomainException("A table session requires a token hash.");
        }

        SessionTokenHash = sessionTokenHash.Trim();
    }
}
