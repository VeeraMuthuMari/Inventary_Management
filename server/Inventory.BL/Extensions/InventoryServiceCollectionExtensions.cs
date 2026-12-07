using FluentValidation;
using Inventory.BL.Interfaces;
using Inventory.BL.Services;
using Inventory.BL.Validators;
using Inventory.Core.Models;
using Inventory.DAL.Interfaces;
using Inventory.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.BL.Extensions;

public static class InventoryServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IErpDashboardRepository, ErpDashboardRepository>();
        services.AddScoped<IErpDashboardService, ErpDashboardService>();
        services.AddScoped<IAccountingRepository, AccountingRepository>();
        services.AddScoped<IAccountingService, AccountingService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IValidator<InventoryMovementRequest>, InventoryMovementValidator>();
        return services;
    }
}
