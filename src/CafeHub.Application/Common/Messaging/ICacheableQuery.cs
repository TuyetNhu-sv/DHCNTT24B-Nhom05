namespace CafeHub.Application.Common.Messaging;

/// <summary>
/// Marks a query whose response can be cached. The key must include every input that changes
/// the response; cached entries are invalidated by mutating the same key from the write side.
/// </summary>
public interface ICacheableQuery
{
    string CacheKey { get; }

    TimeSpan? CacheDuration { get; }
}
