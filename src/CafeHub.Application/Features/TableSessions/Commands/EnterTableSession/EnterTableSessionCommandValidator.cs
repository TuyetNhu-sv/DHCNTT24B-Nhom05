using FluentValidation;

namespace CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;

public sealed class EnterTableSessionCommandValidator : AbstractValidator<EnterTableSessionCommand>
{
    public EnterTableSessionCommandValidator()
    {
        RuleFor(x => x.TableCode)
            .NotEmpty()
            .WithMessage("table.code.required")
            .MaximumLength(32)
            .WithMessage("table.code.too_long");
    }
}
