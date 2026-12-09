using CafeHub.Application.Common.Exceptions;
using CafeHub.Application.Common.Interfaces;
using CafeHub.Application.Features.Orders;
using CafeHub.Application.Features.TableSessions;
using CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;
using CafeHub.Domain.Sessions;
using NSubstitute;
using Shouldly;

namespace CafeHub.Application.UnitTests.Features.TableSessions.Queries;

public sealed class GetCurrentSessionQueryHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Handle_ShouldReturnCurrentSession_WhenTokenBelongsToOpenSession()
    {
        var snapshot = new TableSessionSnapshot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "B05",
            "BA�n 05",
            TableSessionStatus.Open,
            Now.AddMinutes(-10),
            null);

        var response = await HandleAsync(snapshot, tokenHash: "hashed");

        response.TableCode.ShouldBe("B05");
        response.TableName.ShouldBe("BA�n 05");
        response.Status.ShouldBe("Open");
        response.ExpiresAtUtc.ShouldBe(Now.AddMinutes(35));
        response.Orders.ShouldBeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenTokenIsUnknown()
    {
        var exception = await Should.ThrowAsync<NotFoundException>(() => HandleAsync(null, "hashed"));

        exception.Code.ShouldBe("session.not_found");
    }

    [Fact]
    public async Task Handle_ShouldThrowGone_WhenSessionIsClosed()
    {
        var snapshot = new TableSessionSnapshot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "B05",
            "BA�n 05",
            TableSessionStatus.Closed,
            Now.AddHours(-1),
            Now.AddMinutes(-30));

        var exception = await Should.ThrowAsync<GoneException>(() => HandleAsync(snapshot, "hashed"));

        exception.Code.ShouldBe("session.closed");
    }

    [Fact]
    public async Task Handle_ShouldThrowGone_WhenSessionExceededIdleTimeout()
    {
        var snapshot = new TableSessionSnapshot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "B05",
            "BA�n 05",
            TableSessionStatus.Open,
            Now.AddMinutes(-46),
            null);

        var exception = await Should.ThrowAsync<GoneException>(() => HandleAsync(snapshot, "hashed"));

        exception.Code.ShouldBe("session.closed");
    }

    private static Task<CurrentSessionResponse> HandleAsync(
        TableSessionSnapshot? snapshot,
        string tokenHash)
    {
        var reader = Substitute.For<ITableSessionReader>();
        reader.FindByTokenHashAsync(tokenHash, Arg.Any<CancellationToken>()).Returns(snapshot);

        var tokenGenerator = Substitute.For<ITableSessionTokenGenerator>();
        tokenGenerator.Hash("raw-token").Returns(tokenHash);

        var orderReader = Substitute.For<IOrderReader>();
        orderReader.GetBySessionIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<OrderSummaryResponse>>([]));

        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(Now);

        var handler = new GetCurrentSessionQueryHandler(reader, tokenGenerator, orderReader, clock);
        return handler.Handle(
            new GetCurrentSessionQuery("raw-token"),
            TestContext.Current.CancellationToken);
    }
}
