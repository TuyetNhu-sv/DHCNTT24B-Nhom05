namespace CafeHub.Application.Common.Exceptions;

/// <summary>Raised when an unauthenticated caller reaches a secured request.</summary>
public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException()
        : base("auth.required", "Authentication is required.")
    {
    }
}
