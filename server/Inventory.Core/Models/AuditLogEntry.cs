namespace Inventory.Core.Models;

public sealed class AuditLogEntry
{
    public long? UserId { get; init; }
    public required string Module { get; init; }
    public required string Action { get; init; }
    public long? RecordId { get; init; }
    public string? OldValue { get; init; }
    public string? NewValue { get; init; }
    public DateTimeOffset Date { get; init; } = DateTimeOffset.UtcNow;
    public string? IpAddress { get; init; }
}
