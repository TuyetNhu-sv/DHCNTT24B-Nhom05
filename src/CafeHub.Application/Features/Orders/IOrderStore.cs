using CafeHub.Application.Features.Orders;

namespace CafeHub.Application.Features.Orders;

public interface IOrderStore
{
    Task<PlaceOrderResponse> PlaceAsync(
        string sessionTokenHash,
        string? idempotencyKey,
        string? customerLabel,
        IReadOnlyList<PlaceOrderItemRequest> items,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default);

    Task<PlaceOrderResponse> UpdateAsync(
        string sessionTokenHash,
        Guid orderId,
        uint rowVersion,
        IReadOnlyList<PlaceOrderItemRequest> items,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default);

    Task<PlaceOrderResponse> CancelAsync(
        string sessionTokenHash,
        Guid orderId,
        uint rowVersion,
        string? reason,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default);
}

public interface IOrderReader
{
    Task<IReadOnlyList<OrderSummaryResponse>> GetBySessionIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);
}
