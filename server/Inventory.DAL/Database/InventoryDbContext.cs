using Inventory.Core.Entities.Products;
using Inventory.DAL.Products.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Inventory.DAL.Database;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<ProductEntity> Products => Set<ProductEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProductEntityConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
