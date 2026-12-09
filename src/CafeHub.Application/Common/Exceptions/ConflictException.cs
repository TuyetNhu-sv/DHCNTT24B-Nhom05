namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Raised when a request conflicts with the current state of a resource, for example
/// an optimistic concurrency conflict or an order that is already locked for preparation.
/// </summary>
public sealed class ConflictException : AppException
{
    public ConflictException(string code, string message)
        : base(code, message)
    {
    }
}
