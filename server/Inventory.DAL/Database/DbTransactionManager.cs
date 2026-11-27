using System.Data;
using Npgsql;

namespace Inventory.DAL.Database;

public sealed class DbTransactionManager : IDbTransactionManager
{
    private bool _completed;
    private bool _disposed;

    private DbTransactionManager(NpgsqlConnection connection, IDbTransaction transaction)
    {
        Connection = connection;
        Transaction = transaction;
    }

    public IDbConnection Connection { get; }
    public IDbTransaction Transaction { get; }

    public static async Task<DbTransactionManager> BeginAsync(
        IDbConnection connection,
        CancellationToken cancellationToken = default)
    {
        if (connection is not NpgsqlConnection npgsqlConnection)
            throw new InvalidOperationException("A PostgreSQL connection is required.");

        if (connection.State != ConnectionState.Open)
            await npgsqlConnection.OpenAsync(cancellationToken);

        var transaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
        return new DbTransactionManager(npgsqlConnection, transaction);
    }

    public Task CommitAsync(CancellationToken cancellationToken = default) =>
        CommitCoreAsync(cancellationToken);

    private async Task CommitCoreAsync(CancellationToken cancellationToken)
    {
        if (_completed) return;
        await ((NpgsqlTransaction)Transaction).CommitAsync(cancellationToken);
        _completed = true;
    }

    public Task RollbackAsync(CancellationToken cancellationToken = default) =>
        RollbackCoreAsync(cancellationToken);

    private async Task RollbackCoreAsync(CancellationToken cancellationToken)
    {
        if (_completed) return;
        await ((NpgsqlTransaction)Transaction).RollbackAsync(cancellationToken);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        if (!_completed)
            await RollbackAsync();

        await ((NpgsqlTransaction)Transaction).DisposeAsync();
        await ((NpgsqlConnection)Connection).DisposeAsync();
        _disposed = true;
    }
}
