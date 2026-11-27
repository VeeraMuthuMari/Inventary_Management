using FluentValidation;
using Inventory.BL.Interfaces;
using Inventory.BL.Services;
using Inventory.BL.Validators;
using Inventory.Core.Models;
using Inventory.DAL.Interfaces;
using Inventory.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.BL.Extensions;

public static class SalesServiceCollectionExtensions
{
    public static IServiceCollection AddSalesModule(this IServiceCollection services)
    {
        services.AddScoped<ISalesRepository, SalesRepository>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<IValidator<SalesDocumentRequest>, SalesDocumentValidator>();
        return services;
    }
}
