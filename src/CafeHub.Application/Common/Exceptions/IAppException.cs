namespace CafeHub.Application.Common.Exceptions;

/// <summary>
/// Marker for expected application failures that map to a stable problem code.
/// The WebApi layer translates these into RFC 9457 responses.
/// </summary>
public interface IAppException
{
    string Code { get; }
}
