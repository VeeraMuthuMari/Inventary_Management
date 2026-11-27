using System.Data.Common;

namespace Inventory.DAL.Database;

public interface IDatabaseContext : IAsyncDisposable
{
    DbConnection Db { get; }
}
