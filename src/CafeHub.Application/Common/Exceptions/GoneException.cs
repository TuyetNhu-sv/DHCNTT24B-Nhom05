namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Raised when a resource existed but is no longer valid for the caller, for example a table
/// session that has already been paid and closed. The API maps this to HTTP 410 Gone.
/// </summary>
public sealed class GoneException : AppException
{
    public GoneException(string code, string message)
        : base(code, message)
    {
    }
}
