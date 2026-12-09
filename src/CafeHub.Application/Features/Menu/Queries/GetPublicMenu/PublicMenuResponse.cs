namespace CafeHub.Application.Features.Menu.Queries.GetPublicMenu;

/// <summary>Public menu grouped by category, including option groups and their options.</summary>
public sealed record PublicMenuResponse(IReadOnlyList<MenuCategoryResponse> Categories);

public sealed record MenuCategoryResponse(
    Guid Id,
    string Name,
    int SortOrder,
    IReadOnlyList<MenuItemResponse> Items);

public sealed record MenuItemResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal BasePrice,
    string? ImageUrl,
    bool IsAvailable,
    IReadOnlyList<MenuOptionGroupResponse> OptionGroups);

public sealed record MenuOptionGroupResponse(
    Guid Id,
    string Type,
    string Name,
    bool IsRequired,
    int MaxSelections,
    IReadOnlyList<MenuOptionResponse> Options);

public sealed record MenuOptionResponse(
    Guid Id,
    string Name,
    decimal PriceDelta,
    bool IsDefault);
