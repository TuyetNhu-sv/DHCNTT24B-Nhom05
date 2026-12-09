using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;

namespace CafeHub.Application.Features.TableSessions;

/// <summary>
/// Persistence port for the enter-table flow. It performs the get-or-open operation atomically
/// so two guests scanning the same QR at the same time end up in one open session, relying on
/// the filtered unique index on <c>TableSessions(TableId) WHERE Status = 'Open'</c>.
/// </summary>
public interface ITableSessionStore
{
    Task<TableSessionEntry> GetOrOpenAsync(
        string tableCode,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default);
}

/// <summary>Result of entering a table, including the raw token to return to the guest.</summary>
public sealed record TableSessionEntry(
    DiningTable Table,
    TableSession Session,
    string SessionToken,
    bool IsNewSession);
