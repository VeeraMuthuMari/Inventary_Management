using FluentValidation;
using Inventory.BL.DTOs;

namespace Inventory.BL.Validators;

public sealed class MasterRequestValidator : AbstractValidator<MasterRequestDto>
{
    public MasterRequestValidator()
    {
        RuleFor(request => request.Code)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(request => request.Description)
            .MaximumLength(4000);
    }
}
