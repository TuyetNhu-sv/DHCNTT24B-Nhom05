using CafeHub.Domain.Common;

namespace CafeHub.Domain.Orders;

/// <summary>
/// One menu item line in an order. Prices and option names are snapshotted at order time.
/// </summary>
public sealed class OrderItem : Entity
{
    private readonly List<OrderItemModifier> _modifiers = [];

    private OrderItem()
    {
        ItemNameSnapshot = null!;
    }

    private OrderItem(
        Guid menuItemId,
        string itemNameSnapshot,
        decimal basePriceSnapshot,
        int quantity,
        string? sugarLevelSnapshot,
        string? iceLevelSnapshot,
        string? note)
    {
        if (menuItemId == Guid.Empty)
        {
            throw new DomainException("An order item must reference a menu item.");
        }

        if (string.IsNullOrWhiteSpace(itemNameSnapshot))
        {
            throw new DomainException("Order item name is required.");
        }

        if (basePriceSnapshot < 0)
        {
            throw new DomainException("Order item base price cannot be negative.");
        }

        if (quantity <= 0)
        {
            throw new DomainException("Order item quantity must be greater than zero.");
        }

        MenuItemId = menuItemId;
        ItemNameSnapshot = itemNameSnapshot.Trim();
        BasePriceSnapshot = basePriceSnapshot;
        Quantity = quantity;
        SugarLevelSnapshot = NormalizeOptional(sugarLevelSnapshot);
        IceLevelSnapshot = NormalizeOptional(iceLevelSnapshot);
        Note = NormalizeNote(note);
        UnitTotalPrice = basePriceSnapshot;
        LineTotalAmount = basePriceSnapshot * quantity;
    }

    public Guid OrderId { get; private set; }

    public Guid MenuItemId { get; private set; }

    public string ItemNameSnapshot { get; private set; }

    public decimal BasePriceSnapshot { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitTotalPrice { get; private set; }

    public decimal LineTotalAmount { get; private set; }

    public string? SugarLevelSnapshot { get; private set; }

    public string? IceLevelSnapshot { get; private set; }

    public string? Note { get; private set; }

    public IReadOnlyCollection<OrderItemModifier> Modifiers => _modifiers;

    /// <summary>
    /// Builds an item line with a validated modifier snapshot. The caller is expected to be the
    /// order aggregate or the persistence layer rebuilding tracked items.
    /// </summary>
    public static OrderItem Create(
        Guid menuItemId,
        string itemNameSnapshot,
        decimal basePriceSnapshot,
        int quantity,
        string? sugarLevelSnapshot,
        string? iceLevelSnapshot,
        string? note,
        IEnumerable<OrderItemModifierDraft> modifiers)
    {
        var item = new OrderItem(
            menuItemId,
            itemNameSnapshot,
            basePriceSnapshot,
            quantity,
            sugarLevelSnapshot,
            iceLevelSnapshot,
            note);

        foreach (var modifier in modifiers)
        {
            item._modifiers.Add(new OrderItemModifier(
                item.Id,
                modifier.ModifierType,
                modifier.OptionId,
                modifier.OptionNameSnapshot,
                modifier.PriceDeltaSnapshot,
                modifier.Quantity));
        }

        item.RecalculateTotals();
        return item;
    }

    internal void AttachToOrder(Guid orderId)
    {
        if (orderId == Guid.Empty)
        {
            throw new DomainException("Order item must belong to a valid order.");
        }

        OrderId = orderId;
    }

    private void RecalculateTotals()
    {
        var sizeCount = _modifiers.Count(x => x.ModifierType == OrderModifierType.Size);
        if (sizeCount > 1)
        {
            throw new DomainException("Only one size can be selected for an order item.");
        }

        var modifiersTotal = _modifiers.Sum(x => x.LineAmount);
        UnitTotalPrice = BasePriceSnapshot + modifiersTotal;
        LineTotalAmount = UnitTotalPrice * Quantity;

        if (UnitTotalPrice < 0 || LineTotalAmount < 0)
        {
            throw new DomainException("Order item amount cannot be negative.");
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeNote(string? note)
    {
        var normalized = NormalizeOptional(note);
        if (normalized is not null && normalized.Length > 300)
        {
            throw new DomainException("Order item note must not exceed 300 characters.");
        }

        return normalized;
    }
}

public sealed record OrderItemModifierDraft(
    OrderModifierType ModifierType,
    Guid OptionId,
    string OptionNameSnapshot,
    decimal PriceDeltaSnapshot,
    int Quantity);
