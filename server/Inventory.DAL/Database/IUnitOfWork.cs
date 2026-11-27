namespace Inventory.DAL.Database;

public interface IUnitOfWork : IAsyncDisposable
{
    IDbTransactionManager Transaction { get; }
    Task BeginAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
