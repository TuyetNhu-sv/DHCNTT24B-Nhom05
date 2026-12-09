using CafeHub.Domain.Common;
using CafeHub.Domain.Tables;
using Shouldly;

namespace CafeHub.Domain.UnitTests.Tables;

public sealed class DiningTableTests
{
    [Fact]
    public void Constructor_ShouldNormalizeCodeToUpperCase()
    {
        var table = new DiningTable("  b01  ", "Bàn 01", "Tầng trệt");

        table.Code.ShouldBe("B01");
        table.Name.ShouldBe("Bàn 01");
        table.Area.ShouldBe("Tầng trệt");
        table.IsDeleted.ShouldBeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldRejectBlankCode(string code)
    {
        Should.Throw<DomainException>(() => new DiningTable(code, "Bàn 01"));
    }

    [Fact]
    public void Archive_ShouldSetDeletedStateAndUtcTimestamp()
    {
        var table = new DiningTable("B01", "Bàn 01");
        var archivedAt = new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.FromHours(7));

        table.Archive(archivedAt);

        table.IsDeleted.ShouldBeTrue();
        table.DeletedAtUtc.ShouldNotBeNull();
        table.DeletedAtUtc.Value.Offset.ShouldBe(TimeSpan.Zero);
        table.DeletedAtUtc.Value.ShouldBe(archivedAt.ToUniversalTime());
    }

    [Fact]
    public void Archive_ShouldKeepFirstTimestamp_WhenCalledTwice()
    {
        var table = new DiningTable("B01", "Bàn 01");
        var first = DateTimeOffset.UtcNow.AddHours(-1);
        var second = DateTimeOffset.UtcNow;

        table.Archive(first);
        table.Archive(second);

        table.DeletedAtUtc.ShouldBe(first);
    }
}
