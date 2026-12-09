using CafeHub.Domain.Common;

namespace CafeHub.Domain.Menu;

/// <summary>A selectable option in a group, with an optional non-negative price delta.</summary>
public sealed class MenuOption : Entity
{
    private MenuOption()
    {
        Name = null!;
    }

    public MenuOption(
        Guid groupId,
        string name,
        decimal priceDelta = 0,
        bool isDefault = false,
        int sortOrder = 0)
    {
        if (groupId == Guid.Empty)
        {
            throw new DomainException("An option must belong to a group.");
        }

        if (priceDelta < 0)
        {
            throw new DomainException("An option price delta cannot be negative.");
        }

        GroupId = groupId;
        Name = string.IsNullOrWhiteSpace(name)
            ? throw new DomainException("Option name is required.")
            : name.Trim();
        PriceDelta = priceDelta;
        IsDefault = isDefault;
        SortOrder = sortOrder;
    }

    public Guid GroupId { get; private set; }

    public string Name { get; private set; }

    public decimal PriceDelta { get; private set; }

    public bool IsDefault { get; private set; }

    public int SortOrder { get; private set; }
}
