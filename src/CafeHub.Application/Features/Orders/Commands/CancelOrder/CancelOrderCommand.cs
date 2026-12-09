using CafeHub.Application.Common.Messaging;
using CafeHub.Application.Features.Orders;

namespace CafeHub.Application.Features.Orders.Commands.CancelOrder;

/// <summary>
/// Guest cancellation of a pending order. A kitchen-driven cancellation with a mandatory reason
/// belongs to the kitchen slice; guests see the "đã hủy" state immediately.
/// </summary>
public sealed record CancelOrderCommand(
    string? SessionToken,
    Guid OrderId,
    uint RowVersion,
    string? Reason) : ICommand<PlaceOrderResponse>;
