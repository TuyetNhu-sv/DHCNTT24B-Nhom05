namespace CafeHub.Application.Common.Interfaces;

/// <summary>
/// Publishes domain events collected from tracked aggregates after the unit of work is saved.
/// Implemented in Infrastructure so Application stays free of persistence details.
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(CancellationToken cancellationToken = default);
}
