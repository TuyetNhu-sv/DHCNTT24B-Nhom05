using CafeHub.Application.Common.Messaging;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace CafeHub.Application.Common.Behaviors;

/// <summary>
/// Caches responses of queries that implement <see cref="ICacheableQuery"/>. Registered last,
/// so a cache hit skips only the handler; logging, validation and authorization still run.
/// </summary>
public sealed class CachingBehavior<TRequest, TResponse>(IMemoryCache cache)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICacheableQuery cacheableQuery)
        {
            return await next(cancellationToken);
        }

        if (cache.TryGetValue(cacheableQuery.CacheKey, out TResponse? cached) && cached is not null)
        {
            return cached;
        }

        var response = await next(cancellationToken);

        if (response is not null)
        {
            if (cacheableQuery.CacheDuration is { } duration)
            {
                cache.Set(cacheableQuery.CacheKey, response, duration);
            }
            else
            {
                cache.Set(cacheableQuery.CacheKey, response);
            }
        }

        return response;
    }
}
