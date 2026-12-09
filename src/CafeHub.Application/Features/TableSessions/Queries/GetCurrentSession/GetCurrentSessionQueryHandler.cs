using CafeHub.Application.Common.Exceptions;
using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Orders;
using CafeHub.Domain.Orders;
using CafeHub.Domain.Sessions;
using MediatR;

namespace CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;

public sealed class GetCurrentSessionQueryHandler(
    ITableSessionReader tableSessionReader,
    IOrderReader orderReader,
    ITableSessionTokenGenerator tokenGenerator,
    IClock clock)
    : IRequestHandler<GetCurrentSessionQuery, CurrentSessionResponse>
{
    public async Task<CurrentSessionResponse> Handle(
        GetCurrentSessionQuery request,
        CancellationToken cancellationToken)
    {
        var tokenHash = tokenGenerator.Hash(request.SessionToken!);
        var snapshot = await tableSessionReader.FindByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new NotFoundException("session");

        var nowUtc = clock.UtcNow.ToUniversalTime();
        if (snapshot.Status != TableSessionStatus.Open)
        {
            throw new GoneException("session.closed", "This table session has ended.");
        }

        var expiresAtUtc = snapshot.OpenedAtUtc.Add(TableSession.IdleTimeout);
        if (nowUtc >= expiresAtUtc)
        {
            throw new GoneException("session.closed", "This table session has expired. Please scan the QR code again.");
        }

        var orders = await orderReader.GetBySessionIdAsync(snapshot.SessionId, cancellationToken);
        var subtotal = orders
            .Where(order => order.Status != OrderStatus.Cancelled.ToString())
            .Sum(order => order.TotalAmount);
        const decimal discount = 0m;

        return new CurrentSessionResponse(
            snapshot.SessionId,
            snapshot.TableCode,
            snapshot.TableName,
            snapshot.Status.ToString(),
            snapshot.OpenedAtUtc,
            expiresAtUtc,
            snapshot.ClosedAtUtc,
            orders,
            subtotal,
            discount,
            subtotal - discount,
            null);
    }
}
