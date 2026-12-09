using CafeHub.Application.Common.Messaging;
using CafeHub.Application.Features.Orders;

namespace CafeHub.Application.Features.Orders.Commands.UpdateOrder;

public sealed record UpdateOrderCommand(
    string? SessionToken,
    Guid OrderId,
    uint RowVersion,
    IReadOnlyList<PlaceOrderItemRequest> Items) : ICommand<PlaceOrderResponse>;
