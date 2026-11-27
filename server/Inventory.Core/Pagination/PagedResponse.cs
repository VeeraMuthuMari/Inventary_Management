namespace Inventory.Core.Pagination;

public sealed class PagedResponse<T>
{
    public required IReadOnlyCollection<T> Items { get; init; }
    public long TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
