using FluentMigrator;

namespace Inventory.BL.Migrations.Inventory;

[Migration(202611270005)]
public sealed class InventoryModuleMigration : Migration
{
    public override void Up()
    {
        Create.Table("inventory_movement")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_number").AsString(100).NotNullable()
            .WithColumn("movement_type").AsString(50).NotNullable()
            .WithColumn("movement_date").AsDate().NotNullable()
            .WithColumn("source_warehouse_id").AsInt64().Nullable()
            .WithColumn("destination_warehouse_id").AsInt64().Nullable()
            .WithColumn("branch_id").AsInt64().Nullable()
            .WithColumn("status").AsString(30).NotNullable().WithDefaultValue("Draft")
            .WithColumn("notes").AsString(int.MaxValue).Nullable()
            .WithColumn("is_posted").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_date").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_inventory_movement_number")
            .OnTable("inventory_movement").WithSchema("inventory").Columns("document_number");

        Create.Table("inventory_movement_detail")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_id").AsInt64().NotNullable()
            .WithColumn("line_number").AsInt32().NotNullable()
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().Nullable()
            .WithColumn("quantity").AsDecimal(18, 4).NotNullable()
            .WithColumn("unit_cost").AsDecimal(18, 4).NotNullable().WithDefaultValue(0);

        Create.ForeignKey("fk_inventory_movement_detail")
            .FromTable("inventory_movement_detail").InSchema("inventory").ForeignColumn("document_id")
            .ToTable("inventory_movement").InSchema("inventory").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Table("stock_post")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("reference_type").AsString(50).NotNullable()
            .WithColumn("reference_id").AsInt64().NotNullable()
            .WithColumn("posting_key").AsString(100).NotNullable()
            .WithColumn("posted_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("uq_stock_post")
            .OnTable("stock_post").WithSchema("inventory").Columns("reference_type", "reference_id", "posting_key");

        Create.Table("stock_reservation")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().NotNullable()
            .WithColumn("quantity").AsDecimal(18, 4).NotNullable()
            .WithColumn("reference_type").AsString(50).NotNullable()
            .WithColumn("reference_id").AsInt64().NotNullable()
            .WithColumn("status").AsString(30).NotNullable().WithDefaultValue("Reserved")
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("uq_stock_reservation")
            .OnTable("stock_reservation").WithSchema("inventory").Columns("reference_type", "reference_id", "product_id", "warehouse_id");

        Create.Table("product_reorder_level")
            .InSchema("inventory")
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().NotNullable()
            .WithColumn("minimum_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("reorder_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("maximum_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("updated_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.PrimaryKey("pk_product_reorder_level")
            .OnTable("product_reorder_level").WithSchema("inventory").Columns("product_id", "warehouse_id");

        Create.Table("stock_reconciliation")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("movement_id").AsInt64().NotNullable()
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().NotNullable()
            .WithColumn("book_quantity").AsDecimal(18, 4).NotNullable()
            .WithColumn("physical_quantity").AsDecimal(18, 4).NotNullable()
            .WithColumn("difference_quantity").AsDecimal(18, 4).NotNullable()
            .WithColumn("verified_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);
    }

    public override void Down()
    {
        Delete.Table("stock_reconciliation").InSchema("inventory");
        Delete.Table("product_reorder_level").InSchema("inventory");
        Delete.Table("stock_reservation").InSchema("inventory");
        Delete.Table("stock_post").InSchema("inventory");
        Delete.Table("inventory_movement_detail").InSchema("inventory");
        Delete.Table("inventory_movement").InSchema("inventory");
    }
}
