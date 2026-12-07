using Inventory.Core.Entities.Products;
using Inventory.DAL.Database;
using Microsoft.EntityFrameworkCore;

namespace Inventory.UnitTests;

public sealed class ProductEntityConfigurationTests
{
    [Fact]
    public void Product_entity_maps_to_the_existing_inventory_table()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseNpgsql("Host=localhost;Database=inventory;Username=test;Password=test")
            .Options;
        using var context = new InventoryDbContext(options);
        var entity = context.Model.FindEntityType(typeof(ProductEntity));

        Assert.NotNull(entity);
        Assert.Equal("product", entity.GetTableName());
        Assert.Equal("inventory", entity.GetSchema());
        Assert.Equal("jsonb", entity.FindProperty(nameof(ProductEntity.ExtraData))?.GetColumnType());
        Assert.Equal("is_active", entity.FindProperty(nameof(ProductEntity.IsActive))?.GetColumnName());
    }
}
