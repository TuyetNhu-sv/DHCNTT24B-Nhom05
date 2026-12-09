using CafeHub.Domain.Sessions;

namespace CafeHub.Application.Features.TableSessions;

/// <summary>Read model for the current table session, projected without tracking entities.</summary>
public sealed record TableSessionSnapshot(
    Guid SessionId,
    Guid TableId,
    string TableCode,
    string TableName,
    TableSessionStatus Status,
    DateTimeOffset OpenedAtUtc,
    DateTimeOffset? ClosedAtUtc);

/// <summary>Read side of table sessions, implemented with EF Core projections in Infrastructure.</summary>
public interface ITableSessionReader
{
    Task<TableSessionSnapshot?> FindByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);
}
