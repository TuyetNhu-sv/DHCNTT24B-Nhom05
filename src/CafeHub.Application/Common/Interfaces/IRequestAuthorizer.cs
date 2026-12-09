namespace CafeHub.Application.Common.Interfaces;

/// <summary>
/// Evaluates an authorization policy without coupling Application to ASP.NET Core.
/// The WebApi layer implements it over <c>IAuthorizationService</c>.
/// </summary>
public interface IRequestAuthorizer
{
    Task<bool> IsAuthorizedAsync(string policy, CancellationToken cancellationToken = default);
}
