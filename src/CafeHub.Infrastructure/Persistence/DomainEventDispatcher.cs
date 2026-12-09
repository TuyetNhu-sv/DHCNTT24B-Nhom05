using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Common.Messaging;
using CafeHub.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// Collects domain events from tracked aggregates and publishes them through MediatR after the
/// unit of work has been saved. Phase 1 has no outbox: if publishing fails, the transaction is
/// rolled back by the behavior and the client can resync from a GET endpoint.
/// </summary>
public sealed class DomainEventDispatcher(
    CafeHubDbContext dbContext,
    IPublisher publisher,
    ILogger<DomainEventDispatcher> logger)
    : IDomainEventDispatcher
{
    public async Task DispatchAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = dbContext.ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Count > 0)
            .ToList();

        if (aggregates.Count == 0)
        {
            return;
        }

        foreach (var aggregate in aggregates)
        {
            var domainEvents = aggregate.DomainEvents.ToList();
            aggregate.ClearDomainEvents();

            foreach (var domainEvent in domainEvents)
            {
                logger.LogInformation(
                    "Publishing domain event {DomainEventType} from {AggregateType}",
                    domainEvent.GetType().Name,
                    aggregate.GetType().Name);

                var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
                var notification = Activator.CreateInstance(notificationType, domainEvent)
                    ?? throw new InvalidOperationException($"Could not create a notification for {domainEvent.GetType().Name}.");

                await publisher.Publish(notification, cancellationToken);
            }
        }
    }
}
