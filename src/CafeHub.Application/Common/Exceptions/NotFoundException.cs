namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Raised when a requested resource does not exist or is not visible to the caller.
/// The code follows the <c>resource.not_found</c> convention, for example <c>table.not_found</c>.
/// </summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(string resource, object? key = null)
        : base($"{resource}.not_found", key is null ? $"{resource} was not found." : $"{resource} with key '{key}' was not found.")
    {
    }

    public NotFoundException(string code, string message, Exception innerException)
        : base(code, message, innerException)
    {
    }
}
