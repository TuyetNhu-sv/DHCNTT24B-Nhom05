using CafeHub.Domain.Common;
using CafeHub.Domain.Sessions;
using Shouldly;

namespace CafeHub.Domain.UnitTests.Sessions;

public sealed class TableSessionTests
{
    private static readonly DateTimeOffset OpenedAt = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Open_ShouldCreateAnOpenSessionWithIdleExpiry()
    {
        var session = TableSession.Open(Guid.NewGuid(), "hash", OpenedAt);

        session.Status.ShouldBe(TableSessionStatus.Open);
        session.IsOpen.ShouldBeTrue();
        session.OpenedAtUtc.ShouldBe(OpenedAt);
        session.ExpiresAtUtc.ShouldBe(OpenedAt.Add(TimeSpan.FromMinutes(45)));
    }

    [Fact]
    public void Open_ShouldRejectMissingTable()
    {
        Should.Throw<DomainException>(() => TableSession.Open(Guid.Empty, "hash", OpenedAt));
    }

    [Fact]
    public void Open_ShouldRejectMissingTokenHash()
    {
        Should.Throw<DomainException>(() => TableSession.Open(Guid.NewGuid(), " ", OpenedAt));
    }

    [Fact]
    public void IsExpired_ShouldBeTrueAtTheIdleTimeoutBoundary()
    {
        var session = TableSession.Open(Guid.NewGuid(), "hash", OpenedAt);

        session.IsExpired(OpenedAt.AddMinutes(44)).ShouldBeFalse();
        session.IsExpired(OpenedAt.AddMinutes(45)).ShouldBeTrue();
    }

    [Fact]
    public void Close_ShouldSetStatusAndUtcTimestamp()
    {
        var session = TableSession.Open(Guid.NewGuid(), "hash", OpenedAt);
        var closedAt = OpenedAt.AddMinutes(20);

        session.Close(closedAt);

        session.Status.ShouldBe(TableSessionStatus.Closed);
        session.IsOpen.ShouldBeFalse();
        session.ClosedAtUtc.ShouldBe(closedAt);
        session.IsExpired(OpenedAt.AddHours(2)).ShouldBeFalse();
    }

    [Fact]
    public void Close_ShouldKeepFirstClosingTime_WhenCalledTwice()
    {
        var session = TableSession.Open(Guid.NewGuid(), "hash", OpenedAt);
        var firstClose = OpenedAt.AddMinutes(10);

        session.Close(firstClose);
        session.Close(OpenedAt.AddMinutes(30));

        session.ClosedAtUtc.ShouldBe(firstClose);
    }

    [Fact]
    public void RotateTokenHash_ShouldReplaceHashForOpenSession()
    {
        var session = TableSession.Open(Guid.NewGuid(), "old", OpenedAt);

        session.RotateTokenHash("new");

        session.SessionTokenHash.ShouldBe("new");
    }

    [Fact]
    public void RotateTokenHash_ShouldRejectClosedSession()
    {
        var session = TableSession.Open(Guid.NewGuid(), "old", OpenedAt);
        session.Close(OpenedAt.AddMinutes(1));

        Should.Throw<DomainException>(() => session.RotateTokenHash("new"));
    }
}
