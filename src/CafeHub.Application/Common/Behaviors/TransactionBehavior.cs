using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Common.Messaging;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CafeHub.Application.Common.Behaviors;

/// <summary>
/// Wraps every command in a database transaction, saves the unit of work and dispatches the
/// domain events raised by tracked aggregates. Command handlers must not save by themselves.
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse>(
    IUnitOfWork unitOfWork,
    IDomainEventDispatcher domainEventDispatcher,
    ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICommandBase)
        {
            return next(cancellationToken);
        }

        return unitOfWork.ExecuteInTransactionAsync(
            async token =>
            {
                var response = await next(token);

                var saved = await unitOfWork.SaveChangesAsync(token);
                logger.LogInformation(
                    "Saved {SavedRows} row(s) for {RequestName} and dispatching domain events",
                    saved,
                    typeof(TRequest).Name);

                await domainEventDispatcher.DispatchAsync(token);
                return response;
            },
            cancellationToken);
    }
}
