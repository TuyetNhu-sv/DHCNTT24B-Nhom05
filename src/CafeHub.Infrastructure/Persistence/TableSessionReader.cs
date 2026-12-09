using CafeHub.Application.Features.TableSessions;
using Microsoft.EntityFrameworkCore;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>No-tracking projection of a table session joined with its table.</summary>
public sealed class TableSessionReader(CafeHubDbContext dbContext) : ITableSessionReader
{
    public Task<TableSessionSnapshot?> FindByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default) =>
        (from session in dbContext.TableSessions.AsNoTracking()
         join table in dbContext.DiningTables.AsNoTracking() on session.TableId equals table.Id
         where session.SessionTokenHash == tokenHash
         select new TableSessionSnapshot(
             session.Id,
             table.Id,
             table.Code,
             table.Name,
             session.Status,
             session.OpenedAtUtc,
             session.ClosedAtUtc))
        .FirstOrDefaultAsync(cancellationToken);
}
