namespace Inventory.Core.Models;

public sealed class ExpenseRequest
{
    public DateOnly ExpenseDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public long CategoryId { get; set; }
    public long? BranchId { get; set; }
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMode { get; set; } = "Cash";
    public string? ReferenceNumber { get; set; }
    public string? AttachmentUrl { get; set; }
}

public sealed class ExpenseDto
{
    public long Id { get; init; }
    public string ExpenseNumber { get; init; } = string.Empty;
    public DateOnly ExpenseDate { get; init; }
    public long CategoryId { get; init; }
    public long? BranchId { get; init; }
    public string? Description { get; init; }
    public decimal Amount { get; init; }
    public string PaymentMode { get; init; } = "Cash";
    public string? ReferenceNumber { get; init; }
    public string Status { get; init; } = "Posted";
}

public sealed class PaymentRequest
{
    public string PartyType { get; set; } = "Customer";
    public long PartyId { get; set; }
    public long? DocumentId { get; set; }
    public DateOnly PaymentDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string PaymentMode { get; set; } = "Cash";
    public string? TransactionReference { get; set; }
    public decimal Amount { get; set; }
    public string? Remarks { get; set; }
}

public sealed class PaymentDto
{
    public long Id { get; init; }
    public string PaymentNumber { get; init; } = string.Empty;
    public string PartyType { get; init; } = string.Empty;
    public long PartyId { get; init; }
    public long? DocumentId { get; init; }
    public DateOnly PaymentDate { get; init; }
    public string PaymentMode { get; init; } = string.Empty;
    public string? TransactionReference { get; init; }
    public decimal Amount { get; init; }
    public string Status { get; init; } = "Posted";
}

public sealed class LedgerDto
{
    public long Id { get; init; }
    public long PartyId { get; init; }
    public long? DocumentId { get; init; }
    public string EntryType { get; init; } = string.Empty;
    public decimal DebitAmount { get; init; }
    public decimal CreditAmount { get; init; }
    public string? Description { get; init; }
    public DateTimeOffset EntryDate { get; init; }
}

public sealed class OutstandingDto
{
    public long PartyId { get; init; }
    public string PartyCode { get; init; } = string.Empty;
    public string PartyName { get; init; } = string.Empty;
    public decimal OutstandingAmount { get; init; }
}
