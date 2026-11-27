namespace Inventory.DAL.Database;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDatabaseContext _databaseContext;
    private bool _started;
    private bool _completed;
    private bool _disposed;

    public UnitOfWork(IDatabaseContext databaseContext) =>
        _databaseContext = databaseContext;

    private IDbTransactionManager? _transaction;

    public IDbTransactionManager Transaction =>
        _transaction ?? throw new InvalidOperationException("The unit of work has not been started.");

    public async Task BeginAsync(CancellationToken cancellationToken = default)
    {
        if (_started) return;
        _transaction = await DbTransactionManager.BeginAsync(_databaseContext.Db, cancellationToken);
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
