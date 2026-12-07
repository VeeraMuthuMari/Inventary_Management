using Inventory.DAL.Database;
using Inventory.DAL.Seeding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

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
        services.AddOptions<DemoDataOptions>()
            .Bind(configuration.GetSection(DemoDataOptions.SectionName));
        services.AddScoped<IDemoDataSeeder, DemoDataSeeder>();
        services.AddScoped<IDatabaseContext, DatabaseContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        var connectionString = PostgreSqlOptions.ResolveConnectionString(configuration);
        if (!string.IsNullOrWhiteSpace(connectionString))
            services.AddDbContext<InventoryDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
