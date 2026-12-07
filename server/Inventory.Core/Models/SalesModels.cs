namespace Inventory.Core.Models;

public sealed class SalesDocumentLine
{
    public long ProductId { get; set; }
    public long? WarehouseId { get; set; }
    public decimal OrderedQuantity { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TaxPercent { get; set; }
}

public sealed class SalesDocumentRequest
{
    public string DocumentType { get; set; } = "SalesOrder";
    public DateOnly DocumentDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public long? CustomerId { get; set; }
    public long? ReferenceDocumentId { get; set; }
    public long? BranchId { get; set; }
    public long? WarehouseId { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal AdditionalCharges { get; set; }
    public decimal ReceivedAmount { get; set; }
    public string? PaymentMode { get; set; }
    public string? Notes { get; set; }
    public List<SalesDocumentLine> Lines { get; set; } = [];
}

public sealed class SalesDocumentDto
{
    public long Id { get; init; }
    public string DocumentType { get; init; } = string.Empty;
    public string DocumentNumber { get; init; } = string.Empty;
    public DateOnly DocumentDate { get; init; }
    public long? CustomerId { get; init; }
    public long? ReferenceDocumentId { get; init; }
    public long? BranchId { get; init; }
    public long? WarehouseId { get; init; }
    public string Status { get; init; } = "Draft";
    public decimal Subtotal { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal TaxAmount { get; init; }
    public decimal AdditionalCharges { get; init; }
    public decimal GrandTotal { get; init; }
    public decimal ReceivedAmount { get; init; }
    public decimal OutstandingAmount { get; init; }
    public string? Notes { get; init; }
    public bool IsPosted { get; init; }
    public IReadOnlyCollection<SalesDocumentLineDto> Lines { get; init; } = [];
}

public sealed class SalesDocumentLineDto
{
    public long Id { get; init; }
    public long ProductId { get; init; }
    public long? WarehouseId { get; init; }
    public decimal OrderedQuantity { get; init; }
    public decimal DeliveredQuantity { get; init; }
    public decimal InvoicedQuantity { get; init; }
    public decimal ReturnedQuantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal DiscountPercent { get; init; }
    public decimal TaxPercent { get; init; }
    public decimal LineAmount { get; init; }
}
