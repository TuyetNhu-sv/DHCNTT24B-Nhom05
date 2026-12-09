using CafeHub.Application.Common.Messaging;
using CafeHub.Application.Features.Orders;

namespace CafeHub.Application.Features.Orders.Commands.PlaceOrder;

public sealed record PlaceOrderCommand(
    string? SessionToken,
    string? IdempotencyKey,
    string? CustomerLabel,
    IReadOnlyList<PlaceOrderItemRequest> Items) : ICommand<PlaceOrderResponse>;
