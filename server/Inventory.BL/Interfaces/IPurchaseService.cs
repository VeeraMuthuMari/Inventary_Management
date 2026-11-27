using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.BL.Interfaces;

public interface IPurchaseService
{
    Task<PagedResponse<PurchaseDocumentDto>> GetPagedAsync(string? documentType, PagedRequest request, CancellationToken cancellationToken = default);
    Task<PurchaseDocumentDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<PurchaseDocumentDto> CreateAsync(PurchaseDocumentRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(long id, PurchaseDocumentRequest request, CancellationToken cancellationToken = default);
    Task PostAsync(long id, CancellationToken cancellationToken = default);
    Task PostGrnAsync(long id, PurchaseDocumentRequest request, CancellationToken cancellationToken = default);
    Task CancelAsync(long id, CancellationToken cancellationToken = default);
}
