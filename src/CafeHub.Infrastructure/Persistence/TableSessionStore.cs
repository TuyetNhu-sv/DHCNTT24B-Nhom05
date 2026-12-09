using CafeHub.Application.Common.Exceptions;
using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.TableSessions;
using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// Implements the get-or-open table session flow. Concurrent first scans race on the filtered
/// unique index <c>IX_TableSessions_TableId_Open</c>; the loser reloads the winner and joins it.
/// </summary>
public sealed class TableSessionStore(
    CafeHubDbContext dbContext,
    ITableSessionTokenGenerator tokenGenerator)
    : ITableSessionStore
{
    public async Task<TableSessionEntry> GetOrOpenAsync(
        string tableCode,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = DiningTable.NormalizeCode(tableCode);
        var table = await dbContext.DiningTables
            .FirstOrDefaultAsync(candidate => candidate.Code == normalizedCode, cancellationToken)
            ?? throw new NotFoundException("table", normalizedCode);

        // PostgreSQL timestamptz keeps microsecond precision. Truncating here keeps the token
        // deterministic across the create-then-read round trip (otherwise JoinAsync would see a
        // hash mismatch and rotate the token, invalidating the first guest's device).
        var now = TruncateToMicroseconds(nowUtc.ToUniversalTime());
        var openSession = await dbContext.TableSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                session => session.TableId == table.Id && session.Status == TableSessionStatus.Open,
                cancellationToken);

        if (openSession is not null)
        {
            if (!openSession.IsExpired(now))
            {
                var trackedSession = await dbContext.TableSessions
                    .FirstAsync(session => session.Id == openSession.Id, cancellationToken);

                return await JoinAsync(table, trackedSession, cancellationToken);
            }

            // Lazy cleanup of stale sessions (spec Q-03) without touching the change tracker,
            // so two concurrent requests cannot raise a concurrency exception on the same row.
            await dbContext.TableSessions
                .Where(session =>
                    session.TableId == table.Id
                    && session.Status == TableSessionStatus.Open
                    && session.OpenedAtUtc <= now.Subtract(TableSession.IdleTimeout))
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(session => session.Status, TableSessionStatus.Closed)
                        .SetProperty(session => session.ClosedAtUtc, now),
                    cancellationToken);
        }

        var rawToken = tokenGenerator.CreateToken(table.Id, now);
        var newSession = TableSession.Open(table.Id, tokenGenerator.Hash(rawToken), now);
        dbContext.TableSessions.Add(newSession);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return new TableSessionEntry(table, newSession, rawToken, true);
        }
        catch (DbUpdateException exception) when (IsOpenSessionConflict(exception))
        {
            // Another request opened the session first. EF Core rolls back to the savepoint it
            // created for this SaveChanges, so the surrounding transaction is still usable.
            dbContext.Entry(newSession).State = EntityState.Detached;

            var winner = await dbContext.TableSessions
                .FirstAsync(
                    session => session.TableId == table.Id && session.Status == TableSessionStatus.Open,
                    cancellationToken);

            return await JoinAsync(table, winner, cancellationToken);
        }
    }

    private async Task<TableSessionEntry> JoinAsync(
        DiningTable table,
        TableSession session,
        CancellationToken cancellationToken)
    {
        var rawToken = tokenGenerator.CreateToken(table.Id, session.OpenedAtUtc);
        var tokenHash = tokenGenerator.Hash(rawToken);

        if (!string.Equals(tokenHash, session.SessionTokenHash, StringComparison.Ordinal))
        {
            // Only happens when the server key changed (for example a restart without a
            // configured secret). Rotate the hash so the token we return is the valid one.
            session.RotateTokenHash(tokenHash);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return new TableSessionEntry(table, session, rawToken, false);
    }

    private static bool IsOpenSessionConflict(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: Configurations.TableSessionConfiguration.OpenSessionIndexName,
        };

    private static DateTimeOffset TruncateToMicroseconds(DateTimeOffset value)
    {
        const long ticksPerMicrosecond = TimeSpan.TicksPerMillisecond / 1000;
        var utc = value.ToUniversalTime();
        var truncatedTicks = utc.Ticks - (utc.Ticks % ticksPerMicrosecond);
        return new DateTimeOffset(truncatedTicks, TimeSpan.Zero);
    }
}
