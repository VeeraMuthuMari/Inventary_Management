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
            .Bind(configuration.GetSection(PostgreSqlOptions.SectionName))
            .Configure(options =>
            {
                options.ConnectionString = PostgreSqlOptions.ResolveConnectionString(configuration) ?? string.Empty;
            });

        services.AddSingleton<IDbConnectionFactory, PostgreSqlConnectionFactory>();
        services.AddScoped<IDatabaseContext, DatabaseContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
