using Inventory.BL.Validators;
using Inventory.Core.Models;

namespace Inventory.UnitTests;

public sealed class PurchaseDocumentValidatorTests
{
    [Fact]
    public async Task RejectsDocumentWithoutLines()
    {
        var validator = new PurchaseDocumentValidator();
        var result = await validator.ValidateAsync(new PurchaseDocumentRequest
        {
            DocumentType = "PurchaseOrder",
            DocumentDate = DateOnly.FromDateTime(DateTime.UtcNow)
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AcceptsPartialReceiptQuantity()
    {
        var validator = new PurchaseDocumentValidator();
        var result = await validator.ValidateAsync(new PurchaseDocumentRequest
        {
            DocumentType = "GoodsReceiptNote",
            DocumentDate = DateOnly.FromDateTime(DateTime.UtcNow),
            Lines =
            [
                new PurchaseDocumentLine
                {
                    ProductId = 12,
                    OrderedQuantity = 100,
                    Quantity = 25,
                    UnitPrice = 45
                }
            ]
        });

        Assert.True(result.IsValid);
    }
}
