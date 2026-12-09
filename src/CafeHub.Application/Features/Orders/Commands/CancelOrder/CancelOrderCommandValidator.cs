using FluentValidation;

namespace CafeHub.Application.Features.Orders.Commands.CancelOrder;

public sealed class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.SessionToken)
            .NotEmpty().WithMessage("session.token.required")
            .MaximumLength(128).WithMessage("session.token.too_long");

        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("order.id.required");

        RuleFor(x => x.Reason)
            .MaximumLength(300).WithMessage("order.cancel_reason.too_long");
    }
}
