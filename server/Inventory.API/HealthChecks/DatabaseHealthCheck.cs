using Inventory.DAL.Database;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Inventory.API.HealthChecks;

public sealed class DatabaseHealthCheck(IDbConnectionFactory connectionFactory) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            return HealthCheckResult.Healthy("PostgreSQL connection is available.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL connection is unavailable.", exception);
        }
    }
}
