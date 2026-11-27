using Inventory.BL.Validators;
using Inventory.Core.Models;

namespace Inventory.UnitTests;

public sealed class InventoryMovementValidatorTests
{
    [Fact]
    public async Task RejectsMovementWithoutLines()
    {
        var validator = new InventoryMovementValidator();
        var result = await validator.ValidateAsync(new InventoryMovementRequest
        {
            MovementType = "StockAdjustment",
            MovementDate = DateOnly.FromDateTime(DateTime.UtcNow)
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task AcceptsValidTransfer()
    {
        var validator = new InventoryMovementValidator();
        var result = await validator.ValidateAsync(new InventoryMovementRequest
        {
            MovementType = "StockTransfer",
            MovementDate = DateOnly.FromDateTime(DateTime.UtcNow),
            SourceWarehouseId = 1,
            DestinationWarehouseId = 2,
            Lines =
            [
                new InventoryMovementLine
                {
                    ProductId = 10,
                    Quantity = 25,
                    UnitCost = 12
                }
            ]
        });

        Assert.True(result.IsValid);
    }
}
