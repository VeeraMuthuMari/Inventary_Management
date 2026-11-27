using System.Data.Common;

namespace Inventory.DAL.Database;

public sealed class DatabaseContext : IDatabaseContext
{
    public DatabaseContext(IDbConnectionFactory connectionFactory) =>
        Db = connectionFactory.CreateConnection();

    public DbConnection Db { get; }

    public ValueTask DisposeAsync() => Db.DisposeAsync();
}
