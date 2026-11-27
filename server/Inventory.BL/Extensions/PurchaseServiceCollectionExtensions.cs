using FluentValidation;
using Inventory.BL.Interfaces;
using Inventory.BL.Services;
using Inventory.BL.Validators;
using Inventory.Core.Models;
using Inventory.DAL.Interfaces;
using Inventory.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.BL.Extensions;

public static class PurchaseServiceCollectionExtensions
{
    public static IServiceCollection AddPurchaseModule(this IServiceCollection services)
    {
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        services.AddScoped<IInventoryPostingService, InventoryPostingService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<IValidator<PurchaseDocumentRequest>, PurchaseDocumentValidator>();
        return services;
    }
}
