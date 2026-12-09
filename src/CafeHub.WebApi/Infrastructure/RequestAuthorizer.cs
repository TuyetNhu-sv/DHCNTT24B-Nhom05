using CafeHub.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace CafeHub.WebApi.Infrastructure;

/// <summary>
/// Bridges Application authorization requests to ASP.NET Core policies. Policies are defined
/// by the WebApi layer when the corresponding feature is built; Application never references
/// ASP.NET Core types.
/// </summary>
public sealed class RequestAuthorizer(
    IHttpContextAccessor httpContextAccessor,
    IAuthorizationService authorizationService)
    : IRequestAuthorizer
{
    public async Task<bool> IsAuthorizedAsync(string policy, CancellationToken cancellationToken = default)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal is null)
        {
            return false;
        }

        var result = await authorizationService.AuthorizeAsync(principal, policy);
        return result.Succeeded;
    }
}
