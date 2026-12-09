namespace CafeHub.Application.Common.Messaging;

/// <summary>
/// Marks a request that requires a named authorization policy. The policy is evaluated in the
/// pipeline before the handler runs, so a handler never has to check permissions itself.
/// </summary>
public interface ISecuredRequest
{
    string Policy { get; }
}
