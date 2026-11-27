using FluentValidation;
using Inventory.Core.Models;

namespace Inventory.BL.Validators;

public sealed class InventoryMovementValidator : AbstractValidator<InventoryMovementRequest>
{
    public InventoryMovementValidator()
    {
        RuleFor(request => request.MovementType).NotEmpty();
        RuleFor(request => request.MovementDate).NotEqual(default(DateOnly));
        RuleFor(request => request.Lines).NotEmpty();
        RuleForEach(request => request.Lines).ChildRules(line =>
        {
            line.RuleFor(item => item.ProductId).GreaterThan(0);
            line.RuleFor(item => item.Quantity).GreaterThan(0);
            line.RuleFor(item => item.UnitCost).GreaterThanOrEqualTo(0);
        });
    }
}
