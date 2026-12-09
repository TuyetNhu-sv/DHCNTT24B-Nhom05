namespace CafeHub.Domain.Sessions;

/// <summary>Lifecycle of a table session. A table has at most one <see cref="Open"/> session.</summary>
public enum TableSessionStatus
{
    Open = 0,
    Closed = 1,
    Merged = 2,
}
