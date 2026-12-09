using CafeHub.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// Transaction boundary for commands. Uses the provider execution strategy so a transient
/// failure can be retried without leaving a half-open transaction.
/// </summary>
public sealed class UnitOfWork(CafeHubDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        var executionStrategy = dbContext.Database.CreateExecutionStrategy();

        return await executionStrategy.ExecuteAsync(
            async () =>
            {
                await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
                var result = await operation(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return result;
            });
    }
}
