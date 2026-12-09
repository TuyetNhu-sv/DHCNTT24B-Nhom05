namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Raised when a caller exceeds a business rate limit, for example asking for staff more
/// than once per cooldown window. The API exposes the remaining wait through <c>Retry-After</c>.
/// </summary>
public sealed class TooManyRequestsException : AppException
{
    public TooManyRequestsException(string code, int retryAfterSeconds, string message)
        : base(code, message)
    {
        RetryAfterSeconds = retryAfterSeconds;
    }

    public int RetryAfterSeconds { get; }
}
