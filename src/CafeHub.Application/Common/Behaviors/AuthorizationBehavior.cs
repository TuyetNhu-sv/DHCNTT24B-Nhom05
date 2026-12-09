using CafeHub.Application.Common.Exceptions;
using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Common.Messaging;
using MediatR;

namespace CafeHub.Application.Common.Behaviors;

/// <summary>
/// Evaluates the policy declared by <see cref="ISecuredRequest"/> before the handler runs.
/// Returns 401 when the caller is anonymous and 403 when the policy denies the caller.
/// </summary>
public sealed class AuthorizationBehavior<TRequest, TResponse>(
    ICurrentUser currentUser,
    IRequestAuthorizer requestAuthorizer)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ISecuredRequest securedRequest)
        {
            return await next(cancellationToken);
        }

        if (!currentUser.IsAuthenticated)
        {
            throw new UnauthorizedException();
        }

        if (!await requestAuthorizer.IsAuthorizedAsync(securedRequest.Policy, cancellationToken))
        {
            throw new ForbiddenAccessException(securedRequest.Policy);
        }

        return await next(cancellationToken);
    }
}
