namespace CafeHub.Application.Common.Exceptions;

/// <summary>Raised when the caller is authenticated but lacks the required permission.</summary>
public sealed class ForbiddenAccessException : AppException
{
    public ForbiddenAccessException(string policy)
        : base("auth.forbidden", $"The caller is not authorized by policy '{policy}'.")
    {
        Policy = policy;
    }

    public string Policy { get; }
}
