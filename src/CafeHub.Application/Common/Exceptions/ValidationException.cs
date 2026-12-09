namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Raised when one or more FluentValidation validators reject a request.
/// Field names are kept as declared by the validator so clients can map them to form inputs.
/// </summary>
public sealed class ValidationException : AppException
{
    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("validation.failed", "One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
