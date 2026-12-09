using CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;
using Shouldly;

namespace CafeHub.Application.UnitTests.Features.TableSessions.Queries;

public sealed class GetCurrentSessionQueryValidatorTests
{
    private readonly GetCurrentSessionQueryValidator _validator = new();

    [Fact]
    public void Validate_ShouldRejectMissingToken()
    {
        var result = _validator.Validate(new GetCurrentSessionQuery(null));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.ErrorMessage == "session.token.required");
    }

    [Fact]
    public void Validate_ShouldRejectOversizedToken()
    {
        var result = _validator.Validate(new GetCurrentSessionQuery(new string('a', 129)));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.ErrorMessage == "session.token.too_long");
    }

    [Fact]
    public void Validate_ShouldAcceptToken()
    {
        var result = _validator.Validate(new GetCurrentSessionQuery("token"));

        result.IsValid.ShouldBeTrue();
    }
}
