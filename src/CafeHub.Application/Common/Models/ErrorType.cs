namespace CafeHub.Application.Common.Models;

/// <summary>Classifies an <see cref="Error"/> so the API can map it to an HTTP status.</summary>
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
    RateLimited,
    Failure,
}
