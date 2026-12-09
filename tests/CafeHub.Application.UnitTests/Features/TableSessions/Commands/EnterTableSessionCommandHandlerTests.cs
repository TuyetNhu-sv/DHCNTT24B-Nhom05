using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.TableSessions;
using CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;
using CafeHub.Domain.Sessions;
using CafeHub.Domain.Tables;
using NSubstitute;
using Shouldly;

namespace CafeHub.Application.UnitTests.Features.TableSessions.Commands;

public sealed class EnterTableSessionCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Handle_ShouldReturnTokenAndTableForNewSession()
    {
        var table = new DiningTable("B01", "Bàn 01");
        var session = TableSession.Open(table.Id, "hash", Now);
        var store = Substitute.For<ITableSessionStore>();
        store.GetOrOpenAsync("b01", Now, Arg.Any<CancellationToken>())
            .Returns(new TableSessionEntry(table, session, "raw-token", true));
        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(Now);

        var handler = new EnterTableSessionCommandHandler(store, clock);

        var response = await handler.Handle(
            new EnterTableSessionCommand("b01"),
            TestContext.Current.CancellationToken);

        response.SessionId.ShouldBe(session.Id);
        response.SessionToken.ShouldBe("raw-token");
        response.IsNewSession.ShouldBeTrue();
        response.TableCode.ShouldBe("B01");
        response.TableName.ShouldBe("Bàn 01");
        response.ExpiresAtUtc.ShouldBe(Now.Add(TableSession.IdleTimeout));
    }

    [Fact]
    public async Task Handle_ShouldReturnExistingSession_WhenStoreJoinsOpenSession()
    {
        var table = new DiningTable("B05", "Bàn 05");
        var session = TableSession.Open(table.Id, "hash", Now.AddMinutes(-5));
        var store = Substitute.For<ITableSessionStore>();
        store.GetOrOpenAsync("B05", Now, Arg.Any<CancellationToken>())
            .Returns(new TableSessionEntry(table, session, "raw-token", false));
        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(Now);

        var handler = new EnterTableSessionCommandHandler(store, clock);

        var response = await handler.Handle(
            new EnterTableSessionCommand("B05"),
            TestContext.Current.CancellationToken);

        response.IsNewSession.ShouldBeFalse();
        response.ExpiresAtUtc.ShouldBe(Now.AddMinutes(40));
    }
}
