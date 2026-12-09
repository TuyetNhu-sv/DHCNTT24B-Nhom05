using CafeHub.Domain.Common;

namespace CafeHub.Domain.Menu;

/// <summary>A menu category shown as a tab in the guest menu.</summary>
public sealed class Category : AggregateRoot
{
    private Category()
    {
        Name = null!;
    }

    public Category(string name, int sortOrder = 0)
    {
        Name = RequireName(name);
        SortOrder = sortOrder;
        IsActive = true;
    }

    public string Name { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsDeleted { get; private set; }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public void Archive()
    {
        IsDeleted = true;
        IsActive = false;
    }

    private static string RequireName(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? throw new DomainException("Category name is required.")
            : name.Trim();
}
