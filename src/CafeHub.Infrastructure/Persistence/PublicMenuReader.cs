using CafeHub.Application.Features.Menu.Queries.GetPublicMenu;
using Microsoft.EntityFrameworkCore;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// Builds the public menu from four no-tracking projections. Unavailable items stay in the
/// response with <c>IsAvailable = false</c> so the guest UI can show a "Tạm hết" badge.
/// </summary>
public sealed class PublicMenuReader(CafeHubDbContext dbContext) : IPublicMenuReader
{
    public async Task<PublicMenuResponse> GetMenuAsync(CancellationToken cancellationToken = default)
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.SortOrder)
            .ThenBy(category => category.Name)
            .Select(category => new
            {
                category.Id,
                category.Name,
                category.SortOrder,
            })
            .ToListAsync(cancellationToken);

        var items = await dbContext.MenuItems
            .AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Name)
            .Select(item => new
            {
                item.Id,
                item.CategoryId,
                item.Name,
                item.Description,
                item.BasePrice,
                item.ImageUrl,
                item.IsAvailable,
            })
            .ToListAsync(cancellationToken);

        var itemIds = items.Select(item => item.Id).ToArray();

        var groups = await dbContext.MenuOptionGroups
            .AsNoTracking()
            .Where(group => itemIds.Contains(group.MenuItemId))
            .OrderBy(group => group.SortOrder)
            .ThenBy(group => group.Name)
            .Select(group => new
            {
                group.Id,
                group.MenuItemId,
                group.GroupType,
                group.Name,
                group.IsRequired,
                group.MaxSelections,
            })
            .ToListAsync(cancellationToken);

        var groupIds = groups.Select(group => group.Id).ToArray();

        var options = await dbContext.MenuOptions
            .AsNoTracking()
            .Where(option => groupIds.Contains(option.GroupId))
            .OrderBy(option => option.SortOrder)
            .ThenBy(option => option.Name)
            .Select(option => new
            {
                option.Id,
                option.GroupId,
                option.Name,
                option.PriceDelta,
                option.IsDefault,
            })
            .ToListAsync(cancellationToken);

        var optionsByGroup = options
            .GroupBy(option => option.GroupId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<MenuOptionResponse>)group
                    .Select(option => new MenuOptionResponse(
                        option.Id,
                        option.Name,
                        option.PriceDelta,
                        option.IsDefault))
                    .ToArray());

        var groupsByItem = groups
            .GroupBy(group => group.MenuItemId)
            .ToDictionary(
                grouping => grouping.Key,
                grouping => (IReadOnlyList<MenuOptionGroupResponse>)grouping
                    .Select(group => new MenuOptionGroupResponse(
                        group.Id,
                        group.GroupType.ToString(),
                        group.Name,
                        group.IsRequired,
                        group.MaxSelections,
                        optionsByGroup.GetValueOrDefault(group.Id, [])))
                    .ToArray());

        var itemsByCategory = items
            .GroupBy(item => item.CategoryId)
            .ToDictionary(
                grouping => grouping.Key,
                grouping => (IReadOnlyList<MenuItemResponse>)grouping
                    .Select(item => new MenuItemResponse(
                        item.Id,
                        item.Name,
                        item.Description,
                        item.BasePrice,
                        item.ImageUrl,
                        item.IsAvailable,
                        groupsByItem.GetValueOrDefault(item.Id, [])))
                    .ToArray());

        var categoriesResponse = categories
            .Select(category => new MenuCategoryResponse(
                category.Id,
                category.Name,
                category.SortOrder,
                itemsByCategory.GetValueOrDefault(category.Id, [])))
            .ToArray();

        return new PublicMenuResponse(categoriesResponse);
    }
}
