using CafeHub.Domain.Common;

namespace CafeHub.Domain.Orders;

/// <summary>Daily counter for human-friendly order numbers.</summary>
public sealed class OrderNumberCounter
{
    private OrderNumberCounter() { }

    public OrderNumberCounter(string dateKey, int lastValue)
    {
        DateKey = dateKey;
        LastValue = lastValue;
    }

    public string DateKey { get; private set; } = null!;
    public int LastValue { get; private set; }

    public int Next()
    {
        LastValue++;
        return LastValue;
    }
}
