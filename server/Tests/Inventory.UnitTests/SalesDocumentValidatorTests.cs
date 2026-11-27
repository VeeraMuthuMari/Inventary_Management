using Inventory.BL.Validators;
using Inventory.Core.Models;

namespace Inventory.UnitTests;

public sealed class SalesDocumentValidatorTests
{
    [Fact]
    public async Task RejectsDocumentWithoutLines()
    {
        var validator = new SalesDocumentValidator();
        var result = await validator.ValidateAsync(new SalesDocumentRequest
        {
            DocumentType = "SalesOrder",
            DocumentDate = DateOnly.FromDateTime(DateTime.UtcNow)
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AcceptsPartialDeliveryAndValidRates()
    {
        var validator = new SalesDocumentValidator();
        var result = await validator.ValidateAsync(new SalesDocumentRequest
        {
            DocumentType = "DeliveryChallan",
            DocumentDate = DateOnly.FromDateTime(DateTime.UtcNow),
            Lines =
            [
                new SalesDocumentLine
                {
                    ProductId = 15,
                    OrderedQuantity = 50,
                    Quantity = 20,
                    UnitPrice = 125,
                    DiscountPercent = 5,
                    TaxPercent = 18
                }
            ]
        });

        Assert.True(result.IsValid);
    }
}
