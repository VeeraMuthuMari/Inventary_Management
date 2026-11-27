namespace Inventory.Core.Models;

public abstract class BaseEntity
{
    public long Id { get; set; }
    public long? CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;
    public long? UpdatedBy { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
