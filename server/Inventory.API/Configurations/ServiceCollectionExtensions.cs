using Inventory.BL.Migrations;
using Inventory.BL.Extensions;
using Inventory.DAL.Extensions;

namespace Inventory.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryFoundation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInventoryDal(configuration);
        services.AddInventoryMigrations(configuration);
        services.AddMasterModule();
        services.AddPurchaseModule();
        services.AddSalesModule();
        services.AddInventoryModule();
        return services;
    }
}
