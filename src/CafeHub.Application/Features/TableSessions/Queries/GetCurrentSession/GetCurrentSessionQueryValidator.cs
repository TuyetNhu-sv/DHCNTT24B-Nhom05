using FluentValidation;

namespace CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;

public sealed class GetCurrentSessionQueryValidator : AbstractValidator<GetCurrentSessionQuery>
{
    public GetCurrentSessionQueryValidator()
    {
        RuleFor(x => x.SessionToken)
            .NotEmpty()
            .WithMessage("session.token.required")
            .MaximumLength(128)
            .WithMessage("session.token.too_long");
    }
}
