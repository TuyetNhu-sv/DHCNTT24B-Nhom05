using CafeHub.Application.Common.Behaviors;
using FluentValidation;
using Shouldly;

using ValidationException = CafeHub.Application.Common.Exceptions.ValidationException;

namespace CafeHub.Application.UnitTests.Common.Behaviors;

public sealed class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_ShouldCallNext_WhenRequestIsValid()
    {
        var validator = new InlineValidator<TestRequest>();
        validator.RuleFor(request => request.Name).NotEmpty();

        var behavior = new ValidationBehavior<TestRequest, string>([validator]);
        var nextCalled = false;

        var response = await behavior.Handle(
            new TestRequest("Cà phê sữa"),
            _ =>
            {
                nextCalled = true;
                return Task.FromResult("ok");
            },
            CancellationToken.None);

        response.ShouldBe("ok");
        nextCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_ShouldThrowWithFieldErrors_WhenRequestIsInvalid()
    {
        var validator = new InlineValidator<TestRequest>();
        validator.RuleFor(request => request.Name).NotEmpty().WithMessage("name.required");

        var behavior = new ValidationBehavior<TestRequest, string>([validator]);
        var nextCalled = false;

        var exception = await Should.ThrowAsync<ValidationException>(() =>
            behavior.Handle(
                new TestRequest(string.Empty),
                _ =>
                {
                    nextCalled = true;
                    return Task.FromResult("ok");
                },
                CancellationToken.None));

        exception.Code.ShouldBe("validation.failed");
        exception.Errors.ShouldContainKey("Name");
        exception.Errors["Name"].ShouldBe(["name.required"]);
        nextCalled.ShouldBeFalse();
    }

    private sealed record TestRequest(string Name);
}
