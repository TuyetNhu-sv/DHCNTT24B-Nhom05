using CafeHub.Domain.Common;

namespace CafeHub.Domain.Menu;

/// <summary>
/// A menu item is an aggregate root. Its option groups (Size, Topping, Sugar, Ice) belong to
/// the same aggregate and are only changed through this root in later slices.
/// </summary>
public sealed class MenuItem : AggregateRoot
{
    private readonly List<MenuOptionGroup> _optionGroups = [];

    private MenuItem()
    {
        Name = null!;
    }

    public MenuItem(
        Guid categoryId,
        string name,
        decimal basePrice,
        string? description = null,
        string? imageUrl = null,
        int sortOrder = 0)
    {
        if (categoryId == Guid.Empty)
        {
            throw new DomainException("A menu item must belong to a category.");
        }

        if (basePrice < 0)
        {
            throw new DomainException("A menu item price cannot be negative.");
        }

        CategoryId = categoryId;
        Name = RequireName(name);
        BasePrice = basePrice;
        Description = NormalizeOptional(description);
        ImageUrl = NormalizeOptional(imageUrl);
        SortOrder = sortOrder;
        IsActive = true;
        IsAvailable = true;
    }

    public Guid CategoryId { get; private set; }

    public string Name { get; private set; }

    public decimal BasePrice { get; private set; }

    public string? Description { get; private set; }

    public string? ImageUrl { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsAvailable { get; private set; }

    public bool IsDeleted { get; private set; }

    public IReadOnlyCollection<MenuOptionGroup> OptionGroups => _optionGroups;

    public void MarkUnavailable() => IsAvailable = false;

    public void MarkAvailable() => IsAvailable = true;

    public void Archive()
    {
        IsDeleted = true;
        IsActive = false;
        IsAvailable = false;
    }

    private static string RequireName(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? throw new DomainException("Menu item name is required.")
            : name.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
