namespace Inventory.DAL.Database;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDbConnectionFactory _connectionFactory;
    private bool _started;
    private bool _completed;
    private bool _disposed;

    public UnitOfWork(IDbConnectionFactory connectionFactory) =>
        _connectionFactory = connectionFactory;

    private IDbTransactionManager? _transaction;

    public IDbTransactionManager Transaction =>
        _transaction ?? throw new InvalidOperationException("The unit of work has not been started.");

    public async Task BeginAsync(CancellationToken cancellationToken = default)
    {
        if (_started) return;
        var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        _transaction = await DbTransactionManager.BeginAsync(connection, cancellationToken);
        _started = true;
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (!_started) throw new InvalidOperationException("The unit of work has not been started.");
        await Transaction.CommitAsync(cancellationToken);
        _completed = true;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (!_started || _completed) return;
        await Transaction.RollbackAsync(cancellationToken);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        if (_started && !_completed)
            await RollbackAsync();
        if (_started)
            await Transaction.DisposeAsync();
        _disposed = true;
    }
}
