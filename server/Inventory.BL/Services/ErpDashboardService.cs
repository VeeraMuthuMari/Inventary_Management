using Inventory.BL.Interfaces;
using Inventory.Core.Models;
using Inventory.DAL.Interfaces;

namespace Inventory.BL.Services;

public sealed class ErpDashboardService(IErpDashboardRepository repository) : IErpDashboardService
{
    public Task<ErpDashboardDto> GetAsync(CancellationToken cancellationToken = default) =>
        repository.GetAsync(cancellationToken);
}
