using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.BL.Interfaces;

public interface ISalesService
{
    Task<PagedResponse<SalesDocumentDto>> GetPagedAsync(string? documentType, PagedRequest request, CancellationToken cancellationToken = default);
    Task<SalesDocumentDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<SalesDocumentDto> CreateAsync(SalesDocumentRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default);
    Task PostAsync(long id, CancellationToken cancellationToken = default);
    Task PostDeliveryAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default);
    Task PostSalesReturnAsync(long id, SalesDocumentRequest request, CancellationToken cancellationToken = default);
    Task CancelAsync(long id, CancellationToken cancellationToken = default);
}
