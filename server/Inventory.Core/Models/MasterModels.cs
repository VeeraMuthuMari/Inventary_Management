using Inventory.Core.Pagination;

namespace Inventory.Core.Models;

public sealed class MasterRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Dictionary<string, object?> ExtraData { get; set; } = new();
    public bool IsActive { get; set; } = true;
}

public sealed class MasterDto
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public Dictionary<string, object?> ExtraData { get; init; } = new();
    public DateTimeOffset CreatedDate { get; init; }
    public DateTimeOffset? UpdatedDate { get; init; }
    public bool IsActive { get; init; }
}
