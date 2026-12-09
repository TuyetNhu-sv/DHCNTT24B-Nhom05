namespace CafeHub.Application.Common.Interfaces;

/// <summary>
/// Unit of work used by the transaction pipeline behavior. A command handler must not call
/// <see cref="SaveChangesAsync"/> itself: the behavior saves after the handler returns, inside
/// the same transaction, then dispatches domain events.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
