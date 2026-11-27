using FluentValidation;
using Inventory.BL.DTOs;
using Inventory.BL.Interfaces;
using Inventory.BL.Services;
using Inventory.BL.Validators;
using Inventory.DAL.Interfaces;
using Inventory.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.BL.Extensions;

public static class MasterServiceCollectionExtensions
{
    public static IServiceCollection AddMasterModule(this IServiceCollection services)
    {
        services.AddScoped<IMasterRepository, MasterRepository>();
        services.AddScoped<IMasterService, MasterService>();
        services.AddScoped<IValidator<MasterRequestDto>, MasterRequestValidator>();
        return services;
    }
}
