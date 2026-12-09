namespace CafeHub.Domain.Common;

/// <summary>
/// Raised when a domain invariant is violated. Expected business failures may also be modelled
/// with the Result pattern in the Application layer; this exception is for states that must never exist.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
