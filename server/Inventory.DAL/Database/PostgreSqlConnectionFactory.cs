using System.Data;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Inventory.DAL.Database;

public sealed class PostgreSqlOptions
{
    public const string SectionName = "Database";
    public string ConnectionString { get; set; } = string.Empty;
}

public sealed class PostgreSqlConnectionFactory : IDbConnectionFactory
{
    private readonly PostgreSqlOptions _options;

    public PostgreSqlConnectionFactory(IOptions<PostgreSqlOptions> options)
    {
        _options = options.Value;
        if (string.IsNullOrWhiteSpace(_options.ConnectionString))
            throw new InvalidOperationException("Database:ConnectionString is not configured.");

        var builder = new NpgsqlConnectionStringBuilder(_options.ConnectionString);
        if (string.IsNullOrWhiteSpace(builder.Database))
            throw new InvalidOperationException("Database connection string must specify a database.");
    }

    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
