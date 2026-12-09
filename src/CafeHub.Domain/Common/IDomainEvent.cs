namespace CafeHub.Domain.Common;

/// <summary>
/// Marker for something that happened in the domain. Domain projects do not reference MediatR;
/// the Application layer adapts these events into MediatR notifications and dispatches them
/// after the unit of work is saved.
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAtUtc { get; }
}
