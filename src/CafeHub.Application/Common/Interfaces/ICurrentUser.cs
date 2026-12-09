namespace CafeHub.Application.Common.Interfaces;

/// <summary>
/// Identity of the current caller, resolved from the authenticated principal. Values are only
/// ever read from the server-side token; never trust a user id or tenant id sent by the client.
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }

    string? UserName { get; }

    bool IsAuthenticated { get; }

    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string role);
}
