using CafeHub.Application.Common.Interfaces;
using MediatR;

namespace CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;

public sealed class EnterTableSessionCommandHandler(
    ITableSessionStore tableSessionStore,
    IClock clock)
    : IRequestHandler<EnterTableSessionCommand, EnterTableSessionResponse>
{
    public async Task<EnterTableSessionResponse> Handle(
        EnterTableSessionCommand request,
        CancellationToken cancellationToken)
    {
        var entry = await tableSessionStore.GetOrOpenAsync(
            request.TableCode,
            clock.UtcNow,
            cancellationToken);

        return new EnterTableSessionResponse(
            entry.Session.Id,
            entry.SessionToken,
            entry.Session.ExpiresAtUtc,
            entry.IsNewSession,
            entry.Table.Code,
            entry.Table.Name);
    }
}
