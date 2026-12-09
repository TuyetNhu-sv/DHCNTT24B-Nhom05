using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Orders;
using MediatR;

namespace CafeHub.Application.Features.Orders.Commands.PlaceOrder;

public sealed class PlaceOrderCommandHandler(
    IOrderStore orderStore,
    ITableSessionTokenGenerator tokenGenerator,
    IClock clock)
    : IRequestHandler<PlaceOrderCommand, PlaceOrderResponse>
{
    public async Task<PlaceOrderResponse> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenGenerator.Hash(request.SessionToken!);
        return await orderStore.PlaceAsync(
            tokenHash,
            request.IdempotencyKey?.Trim(),
            request.CustomerLabel,
            request.Items,
            clock.UtcNow,
            cancellationToken);
    }
}
