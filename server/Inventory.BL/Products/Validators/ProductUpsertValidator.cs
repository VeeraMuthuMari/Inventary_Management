using FluentValidation;
using Inventory.BL.Products.DTOs;

namespace Inventory.BL.Products.Validators;

public sealed class ProductUpsertValidator : AbstractValidator<ProductUpsertDto>
{
    public ProductUpsertValidator()
    {
        RuleFor(product => product.Code).NotEmpty().MaximumLength(100);
        RuleFor(product => product.Name).NotEmpty().MaximumLength(255);
        RuleFor(product => product.Description).MaximumLength(4000);
        RuleFor(product => product.ExtraData).NotNull();
    }
}
