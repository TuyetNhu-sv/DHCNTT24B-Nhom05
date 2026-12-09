namespace CafeHub.Application.Features.Menu.Queries.GetPublicMenu;

/// <summary>Read side of the public menu, implemented with one no-tracking projection per table.</summary>
public interface IPublicMenuReader
{
    Task<PublicMenuResponse> GetMenuAsync(CancellationToken cancellationToken = default);
}
