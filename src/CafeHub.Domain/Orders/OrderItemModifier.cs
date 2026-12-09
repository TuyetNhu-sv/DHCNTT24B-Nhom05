using CafeHub.Domain.Common;

namespace CafeHub.Domain.Orders;

/// <summary>
/// Snapshot of a selected modifier (size/topping) captured at order time so menu changes do not
/// affect historical orders.
/// </summary>
public sealed class OrderItemModifier : Entity
{
    private OrderItemModifier()
    {
        OptionNameSnapshot = null!;
    }

    public OrderItemModifier(
        Guid orderItemId,
        OrderModifierType modifierType,
        Guid optionId,
        string optionNameSnapshot,
        decimal priceDeltaSnapshot,
        int quantity)
    {
        if (orderItemId == Guid.Empty)
        {
            throw new DomainException("An order item modifier must belong to an order item.");
        }

        if (optionId == Guid.Empty)
        {
            throw new DomainException("A modifier must reference an option.");
        }

        if (string.IsNullOrWhiteSpace(optionNameSnapshot))
        {
            throw new DomainException("Modifier option name is required.");
        }

        if (priceDeltaSnapshot < 0)
        {
            throw new DomainException("Modifier price delta cannot be negative.");
        }

        if (quantity <= 0)
        {
            throw new DomainException("Modifier quantity must be greater than zero.");
        }

        OrderItemId = orderItemId;
        ModifierType = modifierType;
        OptionId = optionId;
        OptionNameSnapshot = optionNameSnapshot.Trim();
        PriceDeltaSnapshot = priceDeltaSnapshot;
        Quantity = quantity;
    }

    public Guid OrderItemId { get; private set; }

    public OrderModifierType ModifierType { get; private set; }

    public Guid OptionId { get; private set; }

    public string OptionNameSnapshot { get; private set; }

    public decimal PriceDeltaSnapshot { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineAmount => PriceDeltaSnapshot * Quantity;
}
