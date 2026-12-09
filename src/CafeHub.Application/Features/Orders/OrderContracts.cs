namespace CafeHub.Application.Features.Orders;

public sealed record PlaceOrderItemRequest(
    Guid MenuItemId,
    int Quantity,
    Guid? SizeOptionId,
    IReadOnlyList<PlaceOrderToppingRequest>? ToppingSelections,
    string? SugarLevel,
    string? IceLevel,
    string? Note);

public sealed record PlaceOrderToppingRequest(Guid OptionId, int Quantity);

public sealed record PlaceOrderResponse(
    Guid OrderId,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    uint RowVersion);

public sealed record OrderModifierResponse(
    string Type,
    Guid OptionId,
    string Name,
    decimal PriceDelta,
    int Quantity);

public sealed record OrderItemResponse(
    Guid OrderItemId,
    Guid MenuItemId,
    string ItemName,
    decimal BasePrice,
    int Quantity,
    decimal UnitTotalPrice,
    decimal LineTotalAmount,
    string? SugarLevel,
    string? IceLevel,
    string? Note,
    IReadOnlyList<OrderModifierResponse> Modifiers);

public sealed record OrderSummaryResponse(
    Guid OrderId,
    string OrderNumber,
    string Status,
    string? CustomerLabel,
    decimal TotalAmount,
    DateTimeOffset CreatedAtUtc,
    uint RowVersion,
    IReadOnlyList<OrderItemResponse> Items);
