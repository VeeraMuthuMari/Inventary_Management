namespace Inventory.BL.Migrations;

public sealed class MigrationOptions
{
    public const string SectionName = "Migration";
    public bool AllowProductionMigrations { get; set; }
    public bool AutoMigrateOnStartup { get; set; }
}
