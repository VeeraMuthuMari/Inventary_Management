using Inventory.DAL.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.DAL.Extensions;

public static class DalServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryDal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<PostgreSqlOptions>()
            .Bind(configuration.GetSection(PostgreSqlOptions.SectionName));

        services.AddSingleton<IDbConnectionFactory, PostgreSqlConnectionFactory>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
