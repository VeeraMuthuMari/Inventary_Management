namespace Inventory.Core.Models;

public sealed class InventoryMovementRequest
{
    public string MovementType { get; set; } = "StockAdjustment";
    public DateOnly MovementDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public long? SourceWarehouseId { get; set; }
    public long? DestinationWarehouseId { get; set; }
    public long? BranchId { get; set; }
    public string? Notes { get; set; }
    public List<InventoryMovementLine> Lines { get; set; } = [];
}

public sealed class InventoryMovementLine
{
    public long ProductId { get; set; }
    public long? WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
}

public sealed class InventoryMovementDto
{
    public long Id { get; init; }
    public string DocumentNumber { get; init; } = string.Empty;
    public string MovementType { get; init; } = string.Empty;
    public DateOnly MovementDate { get; init; }
    public long? SourceWarehouseId { get; init; }
    public long? DestinationWarehouseId { get; init; }
    public long? BranchId { get; init; }
    public string Status { get; init; } = "Draft";
    public string? Notes { get; init; }
    public bool IsPosted { get; init; }
    public IReadOnlyCollection<InventoryMovementLineDto> Lines { get; init; } = [];
}

public sealed class InventoryMovementLineDto
{
    public long Id { get; init; }
    public long ProductId { get; init; }
    public long? WarehouseId { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitCost { get; init; }
}

public sealed class StockBalanceDto
{
    public long ProductId { get; init; }
    public long WarehouseId { get; init; }
    public decimal Quantity { get; init; }
    public decimal WeightedAverageCost { get; init; }
    public decimal StockValue => Quantity * WeightedAverageCost;
}

public sealed class StockLedgerDto
{
    public long Id { get; init; }
    public long ProductId { get; init; }
    public long? WarehouseId { get; init; }
    public string MovementType { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public decimal UnitCost { get; init; }
    public string ReferenceType { get; init; } = string.Empty;
    public long ReferenceId { get; init; }
    public DateTimeOffset CreatedDate { get; init; }
}

public sealed class ErpDashboardDto
{
    public decimal TotalSales { get; init; }
    public decimal TotalPurchases { get; init; }
    public decimal StockValue { get; init; }
    public decimal NetProfit { get; init; }
    public decimal CustomerOutstanding { get; init; }
    public decimal SupplierOutstanding { get; init; }
    public decimal TodaySales { get; init; }
    public decimal TodayPurchases { get; init; }
    public long TotalItems { get; init; }
    public long LowStockItems { get; init; }
    public long OutOfStockItems { get; init; }
    public IReadOnlyCollection<MonthlyAmountDto> MonthlySales { get; init; } = [];
    public IReadOnlyCollection<MonthlyAmountDto> MonthlyPurchases { get; init; } = [];
    public IReadOnlyCollection<TopSellingItemDto> TopSellingItems { get; init; } = [];
    public IReadOnlyCollection<StockCategoryDto> StockCategories { get; init; } = [];
}

public sealed class MonthlyAmountDto
{
    public string Month { get; init; } = string.Empty;
    public decimal Amount { get; init; }
}

public sealed class TopSellingItemDto
{
    public long ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public decimal Amount { get; init; }
}

public sealed class StockCategoryDto
{
    public string CategoryName { get; init; } = string.Empty;
    public decimal StockValue { get; init; }
}
