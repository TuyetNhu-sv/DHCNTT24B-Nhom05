using CafeHub.Application.Common.Messaging;

namespace CafeHub.Application.Features.Menu.Queries.GetPublicMenu;

/// <summary>
/// The menu is public and changes rarely, so the response is cached in-process for a short
/// window. Any future admin write must invalidate <see cref="CacheKey"/>.
/// </summary>
public sealed record GetPublicMenuQuery : IQuery<PublicMenuResponse>, ICacheableQuery
{
    public string CacheKey => "public-menu:v1";

    public TimeSpan? CacheDuration => TimeSpan.FromSeconds(30);
}
