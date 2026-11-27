using Inventory.BL.DTOs;
using Inventory.Core.Pagination;

namespace Inventory.BL.Interfaces;

public interface IMasterService
{
    Task<PagedResponse<MasterResponseDto>> GetPagedAsync(string masterKey, PagedRequest request, CancellationToken cancellationToken = default);
    Task<MasterResponseDto> GetByIdAsync(string masterKey, long id, CancellationToken cancellationToken = default);
    Task<long> CreateAsync(string masterKey, MasterRequestDto request, CancellationToken cancellationToken = default);
    Task UpdateAsync(string masterKey, long id, MasterRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(string masterKey, long id, CancellationToken cancellationToken = default);
}
