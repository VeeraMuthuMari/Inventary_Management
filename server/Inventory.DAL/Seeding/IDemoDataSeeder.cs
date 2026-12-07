namespace Inventory.DAL.Seeding;

public interface IDemoDataSeeder
{
    Task SeedAsync(bool isDevelopment, CancellationToken cancellationToken = default);
}
