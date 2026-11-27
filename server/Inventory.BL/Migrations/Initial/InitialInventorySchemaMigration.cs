using FluentMigrator;

namespace Inventory.BL.Migrations.Initial;

[Migration(202611270001)]
public sealed class InitialInventorySchemaMigration : Migration
{
    public override void Up()
    {
        Create.Schema("inventory");
    }

    public override void Down()
    {
        Delete.Schema("inventory");
    }
}
