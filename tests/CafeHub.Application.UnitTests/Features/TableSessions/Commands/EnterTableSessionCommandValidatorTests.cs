using CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;
using Shouldly;

namespace CafeHub.Application.UnitTests.Features.TableSessions.Commands;

public sealed class EnterTableSessionCommandValidatorTests
{
    private readonly EnterTableSessionCommandValidator _validator = new();

    [Fact]
    public void Validate_ShouldRejectEmptyTableCode()
    {
        var result = _validator.Validate(new EnterTableSessionCommand(" "));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.ErrorMessage == "table.code.required");
    }

    [Fact]
    public void Validate_ShouldRejectTooLongTableCode()
    {
        var result = _validator.Validate(new EnterTableSessionCommand(new string('A', 33)));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.ErrorMessage == "table.code.too_long");
    }

    [Fact]
    public void Validate_ShouldAcceptNormalTableCode()
    {
        var result = _validator.Validate(new EnterTableSessionCommand("B01"));

        result.IsValid.ShouldBeTrue();
    }
}
