using CafeHub.Domain.Common;
using MediatR;

namespace CafeHub.Application.Common.Messaging;

/// <summary>
/// Adapts a domain event to a MediatR notification. The Domain project does not reference
/// MediatR, so this wrapper lives in Application and is created by the dispatcher.
/// </summary>
public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;
