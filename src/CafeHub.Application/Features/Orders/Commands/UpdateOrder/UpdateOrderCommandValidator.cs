using FluentValidation;

namespace CafeHub.Application.Features.Orders.Commands.UpdateOrder;

public sealed class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(x => x.SessionToken)
            .NotEmpty().WithMessage("session.token.required")
            .MaximumLength(128).WithMessage("session.token.too_long");

        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("order.id.required");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("order.items.required");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.MenuItemId).NotEmpty().WithMessage("order.item.menu_item.required");
            item.RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("order.item.quantity.invalid");
            item.RuleFor(x => x.Note).MaximumLength(300).WithMessage("order.item.note.too_long");
            item.RuleFor(x => x.SugarLevel).MaximumLength(32).WithMessage("order.item.sugar_level.too_long");
            item.RuleFor(x => x.IceLevel).MaximumLength(32).WithMessage("order.item.ice_level.too_long");
            item.RuleForEach(x => x.ToppingSelections).ChildRules(t =>
            {
                t.RuleFor(x => x.OptionId).NotEmpty().WithMessage("order.item.topping.required");
                t.RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("order.item.topping.quantity.invalid");
            });
        });
    }
}
