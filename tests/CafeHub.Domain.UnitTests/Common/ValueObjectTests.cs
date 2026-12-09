using CafeHub.Domain.Common;
using Shouldly;

namespace CafeHub.Domain.UnitTests.Common;

public sealed class ValueObjectTests
{
    [Fact]
    public void Equality_ShouldBeStructural_ForSameComponents()
    {
        var left = new TestValueObject("05", "Tầng 1");
        var right = new TestValueObject("05", "Tầng 1");

        left.ShouldBe(right);
        (left == right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void Equality_ShouldFail_WhenAnyComponentDiffers()
    {
        var left = new TestValueObject("05", "Tầng 1");
        var right = new TestValueObject("05", "Tầng 2");

        left.ShouldNotBe(right);
        (left != right).ShouldBeTrue();
    }

    private sealed class TestValueObject(string code, string area) : ValueObject
    {
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return code;
            yield return area;
        }
    }
}
