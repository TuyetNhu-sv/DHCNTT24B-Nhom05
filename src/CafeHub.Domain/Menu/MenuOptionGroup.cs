using CafeHub.Domain.Common;

namespace CafeHub.Domain.Menu;

/// <summary>A group of options attached to a menu item, for example "Chọn Size".</summary>
public sealed class MenuOptionGroup : Entity
{
    private readonly List<MenuOption> _options = [];

    private MenuOptionGroup()
    {
        Name = null!;
    }

    public MenuOptionGroup(
        Guid menuItemId,
        MenuOptionGroupType groupType,
        string name,
        bool isRequired,
        int maxSelections,
        int sortOrder = 0)
    {
        if (menuItemId == Guid.Empty)
        {
            throw new DomainException("An option group must belong to a menu item.");
        }

        if (maxSelections <= 0)
        {
            throw new DomainException("An option group must allow at least one selection.");
        }

        MenuItemId = menuItemId;
        GroupType = groupType;
        Name = string.IsNullOrWhiteSpace(name)
            ? throw new DomainException("Option group name is required.")
            : name.Trim();
        IsRequired = isRequired;
        MaxSelections = maxSelections;
        SortOrder = sortOrder;
    }

    public Guid MenuItemId { get; private set; }

    public MenuOptionGroupType GroupType { get; private set; }

    public string Name { get; private set; }

    public bool IsRequired { get; private set; }

    public int MaxSelections { get; private set; }

    public int SortOrder { get; private set; }

    public IReadOnlyCollection<MenuOption> Options => _options;
}
