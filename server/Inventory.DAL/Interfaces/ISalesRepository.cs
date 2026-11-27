using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.DAL.Interfaces;

public interface ISalesRepository
{
    Task<PagedResponse<SalesDocumentDto>> GetPagedAsync(string? documentType, PagedRequest request, CancellationToken cancellationToken = default);
    Task<SalesDocumentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<long> CreateAsync(SalesDocumentRequest request, string documentNumber, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default);
    Task<bool> PostAsync(long id, string postingKey, CancellationToken cancellationToken = default);
    Task<bool> UpdateDeliveredQuantitiesAsync(long id, IReadOnlyCollection<InventoryPostingLine> lines, CancellationToken cancellationToken = default);
    Task<bool> UpdateReturnedQuantitiesAsync(long id, IReadOnlyCollection<InventoryPostingLine> lines, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(long id, CancellationToken cancellationToken = default);
}
