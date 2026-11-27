using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Inventory.DAL.Database;

public sealed class PostgreSqlOptions
{
    public const string SectionName = "Database";
    public string ConnectionString { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 5432;
    public string Database { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public static string? ResolveConnectionString(IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        var configuredConnectionString = section["ConnectionString"];
        if (!string.IsNullOrWhiteSpace(configuredConnectionString))
            return configuredConnectionString;

        var host = section["Host"];
        var database = section["Database"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(database))
            return null;

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = section.GetValue<int?>("Port") ?? 5432,
            Database = database,
            Username = section["Username"] ?? string.Empty,
            Password = section["Password"] ?? string.Empty,
            Pooling = true
        };
        return builder.ConnectionString;
    }
}

public sealed class PostgreSqlConnectionFactory : IDbConnectionFactory
{
    private readonly PostgreSqlOptions _options;

    public PostgreSqlConnectionFactory(IOptions<PostgreSqlOptions> options)
    {
        _options = options.Value;
        if (string.IsNullOrWhiteSpace(_options.ConnectionString) &&
            !string.IsNullOrWhiteSpace(_options.Host) &&
            !string.IsNullOrWhiteSpace(_options.Database))
        {
            var generatedConnectionString = new NpgsqlConnectionStringBuilder
            {
                Host = _options.Host,
                Port = _options.Port,
                Database = _options.Database,
                Username = _options.Username,
                Password = _options.Password,
                Pooling = true
            };
            _options.ConnectionString = generatedConnectionString.ConnectionString;
        }

        if (string.IsNullOrWhiteSpace(_options.ConnectionString))
            throw new InvalidOperationException(
                "Configure Database:ConnectionString or Database:Host and Database:Database.");

        var builder = new NpgsqlConnectionStringBuilder(_options.ConnectionString);
        if (string.IsNullOrWhiteSpace(builder.Database))
            throw new InvalidOperationException("Database connection string must specify a database.");
    }

    public async Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = CreateConnection();
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    public DbConnection CreateConnection() => new NpgsqlConnection(_options.ConnectionString);
}
