namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Base class for expected application failures. Unexpected failures must not be derived
/// from this type, so the API can distinguish "handled" failures from real bugs.
/// </summary>
public abstract class AppException : Exception, IAppException
{
    protected AppException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    protected AppException(string code, string message, Exception innerException)
        : base(message, innerException)
    {
        Code = code;
    }

    public string Code { get; }
}
