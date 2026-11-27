using Inventory.Core.Models;
using Inventory.Core.Pagination;

namespace Inventory.DAL.Interfaces;

public interface IMasterRepository
{
    Task<PagedResponse<MasterDto>> GetPagedAsync(
        string masterKey,
        PagedRequest request,
        CancellationToken cancellationToken = default);

    Task<MasterDto?> GetByIdAsync(
        string masterKey,
        long id,
        CancellationToken cancellationToken = default);

    Task<long> CreateAsync(
        string masterKey,
        MasterRequest request,
        long? userId,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        string masterKey,
        long id,
        MasterRequest request,
        long? userId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        string masterKey,
        long id,
        CancellationToken cancellationToken = default);
}
