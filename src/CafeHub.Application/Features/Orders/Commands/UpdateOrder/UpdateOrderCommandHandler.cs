using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Orders;
using MediatR;

namespace CafeHub.Application.Features.Orders.Commands.UpdateOrder;

public sealed class UpdateOrderCommandHandler(
    IOrderStore orderStore,
    ITableSessionTokenGenerator tokenGenerator,
    IClock clock)
    : IRequestHandler<UpdateOrderCommand, PlaceOrderResponse>
{
    public async Task<PlaceOrderResponse> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenGenerator.Hash(request.SessionToken!);
        return await orderStore.UpdateAsync(tokenHash, request.OrderId, request.RowVersion, request.Items, clock.UtcNow, cancellationToken);
    }
}
