using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Inventory.API.HealthChecks;

public sealed class MigrationStartupState
{
    private int _succeeded;

    public bool IsSuccessful => Volatile.Read(ref _succeeded) == 1;

    public void MarkSucceeded() => Interlocked.Exchange(ref _succeeded, 1);

    public void MarkFailed() => Interlocked.Exchange(ref _succeeded, 0);
}

public sealed class MigrationStartupHealthCheck(MigrationStartupState migrationState) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var result = migrationState.IsSuccessful
            ? HealthCheckResult.Healthy("Database migrations completed successfully.")
            : HealthCheckResult.Unhealthy("Database migrations did not complete successfully.");

        return Task.FromResult(result);
    }
}
