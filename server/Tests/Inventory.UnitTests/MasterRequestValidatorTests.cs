using Inventory.BL.DTOs;
using Inventory.BL.Validators;

namespace Inventory.UnitTests;

public sealed class MasterRequestValidatorTests
{
    [Fact]
    public async Task RejectsMissingCodeAndName()
    {
        var validator = new MasterRequestValidator();
        var result = await validator.ValidateAsync(new MasterRequestDto());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Code");
        Assert.Contains(result.Errors, error => error.PropertyName == "Name");
    }

    [Fact]
    public async Task AcceptsValidMasterRequest()
    {
        var validator = new MasterRequestValidator();
        var result = await validator.ValidateAsync(new MasterRequestDto
        {
            Code = "BRAND-001",
            Name = "Primary Brand",
            IsActive = true
        });

        Assert.True(result.IsValid);
    }
}
