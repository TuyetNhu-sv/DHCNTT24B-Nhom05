using CafeHub.Domain.Common;

namespace CafeHub.Domain.Orders;

/// <summary>
/// Order aggregate root. Created by guests within an open table session.
/// Prices are snapshotted at creation; status transitions are enforced by domain methods.
/// </summary>
public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
        OrderNumber = null!;
    }

    private Order(
        Guid tableSessionId,
        string orderNumber,
        string? customerLabel,
        DateTimeOffset createdAtUtc,
        string? idempotencyKey,
        IEnumerable<OrderItem> items)
    {
        if (tableSessionId == Guid.Empty)
        {
            throw new DomainException("An order must belong to a table session.");
        }

        if (string.IsNullOrWhiteSpace(orderNumber))
        {
            throw new DomainException("Order number is required.");
        }

        TableSessionId = tableSessionId;
        OrderNumber = orderNumber.Trim();
        CustomerLabel = NormalizeLabel(customerLabel);
        Status = OrderStatus.Pending;
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
        IdempotencyKey = NormalizeOptional(idempotencyKey);

        foreach (var item in items)
        {
            item.AttachToOrder(Id);
            _items.Add(item);
        }

        if (_items.Count == 0)
        {
            throw new DomainException("An order must contain at least one item.");
        }

        SubtotalAmount = _items.Sum(x => x.LineTotalAmount);
    }

    public Guid TableSessionId { get; private set; }

    public string OrderNumber { get; private set; }

    public string? CustomerLabel { get; private set; }

    public OrderStatus Status { get; private set; }

    public decimal SubtotalAmount { get; private set; }

    public string? CancelReason { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? PreparingAtUtc { get; private set; }

    public DateTimeOffset? ServedAtUtc { get; private set; }

    public string? IdempotencyKey { get; private set; }

    /// <summary>PostgreSQL <c>xmin</c> concurrency token.</summary>
    public uint RowVersion { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;

    public static Order Place(
        Guid tableSessionId,
        string orderNumber,
        string? customerLabel,
        DateTimeOffset createdAtUtc,
        string? idempotencyKey,
        IEnumerable<OrderItem> items) =>
        new(tableSessionId, orderNumber, customerLabel, createdAtUtc, idempotencyKey, items);

    public void UpdateItems(IEnumerable<OrderItem> items)
    {
        EnsurePending("order.locked_in_preparation", "This order can no longer be updated because it is already being prepared.");

        _items.Clear();
        foreach (var item in items)
        {
            item.AttachToOrder(Id);
            _items.Add(item);
        }

        if (_items.Count == 0)
        {
            throw new DomainException("An order must contain at least one item.");
        }

        SubtotalAmount = _items.Sum(x => x.LineTotalAmount);
    }

    public void Cancel(string reason, DateTimeOffset cancelledAtUtc)
    {
        EnsurePending("order.locked_in_preparation", "This order can no longer be cancelled because it is already being prepared.");

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Cancel reason is required.");
        }

        Status = OrderStatus.Cancelled;
        CancelReason = reason.Trim();
        _ = cancelledAtUtc;
    }

    public void StartPreparing(DateTimeOffset startedAtUtc)
    {
        if (Status != OrderStatus.Pending)
        {
            throw new DomainException("Only a pending order can start preparing.");
        }

        Status = OrderStatus.Preparing;
        PreparingAtUtc = startedAtUtc.ToUniversalTime();
    }

    public void MarkServed(DateTimeOffset servedAtUtc)
    {
        if (Status != OrderStatus.Preparing)
        {
            throw new DomainException("Only a preparing order can be marked as served.");
        }

        Status = OrderStatus.Served;
        ServedAtUtc = servedAtUtc.ToUniversalTime();
    }

    private void EnsurePending(string code, string message)
    {
        if (Status != OrderStatus.Pending)
        {
            throw new OrderLockedException(code, message);
        }
    }

    private static string? NormalizeLabel(string? label)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            return null;
        }

        var trimmed = label.Trim();
        if (trimmed.Length > 64)
        {
            throw new DomainException("Customer label must not exceed 64 characters.");
        }

        return trimmed;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>
/// Domain exception mapped to 409 when an order is no longer editable.
/// </summary>
public sealed class OrderLockedException : DomainException
{
    public OrderLockedException(string code, string message) : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}
