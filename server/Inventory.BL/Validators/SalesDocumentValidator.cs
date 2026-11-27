using FluentValidation;
using Inventory.Core.Models;

namespace Inventory.BL.Validators;

public sealed class SalesDocumentValidator : AbstractValidator<SalesDocumentRequest>
{
    public SalesDocumentValidator()
    {
        RuleFor(request => request.DocumentType).NotEmpty();
        RuleFor(request => request.DocumentDate).NotEqual(default(DateOnly));
        RuleFor(request => request.Lines).NotEmpty();
        RuleForEach(request => request.Lines).ChildRules(line =>
        {
            line.RuleFor(item => item.ProductId).GreaterThan(0);
            line.RuleFor(item => item.Quantity).GreaterThan(0);
            line.RuleFor(item => item.UnitPrice).GreaterThanOrEqualTo(0);
            line.RuleFor(item => item.DiscountPercent).InclusiveBetween(0, 100);
            line.RuleFor(item => item.TaxPercent).InclusiveBetween(0, 100);
        });
    }
}
