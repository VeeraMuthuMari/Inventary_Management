using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.DAL.Interfaces;

public interface IPurchaseRepository
{
    Task<PagedResponse<PurchaseDocumentDto>> GetPagedAsync(string? documentType, PagedRequest request, CancellationToken cancellationToken = default);
    Task<PurchaseDocumentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<long> CreateAsync(PurchaseDocumentRequest request, string documentNumber, CancellationToken cancellationToken = default);
    Task UpdateAsync(long id, PurchaseDocumentRequest request, CancellationToken cancellationToken = default);
    Task<bool> PostAsync(long id, string postingKey, CancellationToken cancellationToken = default);
    Task<bool> UpdateReceiptQuantitiesAsync(long id, IReadOnlyCollection<InventoryPostingLine> lines, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(long id, CancellationToken cancellationToken = default);
}
