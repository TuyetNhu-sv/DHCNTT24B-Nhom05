using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Orders;
using MediatR;

namespace CafeHub.Application.Features.Orders.Commands.CancelOrder;

public sealed class CancelOrderCommandHandler(
    IOrderStore orderStore,
    ITableSessionTokenGenerator tokenGenerator,
    IClock clock)
    : IRequestHandler<CancelOrderCommand, PlaceOrderResponse>
{
    public async Task<PlaceOrderResponse> Handle(
        CancelOrderCommand request,
        CancellationToken cancellationToken)
    {
        var tokenHash = tokenGenerator.Hash(request.SessionToken!);
        return await orderStore.CancelAsync(
            tokenHash,
            request.OrderId,
            request.RowVersion,
            request.Reason,
            clock.UtcNow,
            cancellationToken);
    }
}
