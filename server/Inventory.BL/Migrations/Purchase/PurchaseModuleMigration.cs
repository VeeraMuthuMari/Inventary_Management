using FluentMigrator;

namespace Inventory.BL.Migrations.Purchase;

[Migration(202611270003)]
public sealed class PurchaseModuleMigration : Migration
{
    public override void Up()
    {
        Create.Table("supplier")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("code").AsString(100).NotNullable()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("supplier_type").AsString(50).NotNullable().WithDefaultValue("Supplier")
            .WithColumn("mobile_number").AsString(30).Nullable()
            .WithColumn("email").AsString(255).Nullable()
            .WithColumn("tax_number").AsString(100).Nullable()
            .WithColumn("credit_limit").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("opening_balance").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("payment_terms").AsString(255).Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("purchase_document")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_type").AsString(50).NotNullable()
            .WithColumn("document_number").AsString(100).NotNullable()
            .WithColumn("document_date").AsDate().NotNullable()
            .WithColumn("supplier_id").AsInt64().Nullable()
            .WithColumn("reference_document_id").AsInt64().Nullable()
            .WithColumn("branch_id").AsInt64().Nullable()
            .WithColumn("warehouse_id").AsInt64().Nullable()
            .WithColumn("status").AsString(30).NotNullable().WithDefaultValue("Draft")
            .WithColumn("subtotal").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("discount_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("tax_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("additional_charges").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("grand_total").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("paid_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("notes").AsString(int.MaxValue).Nullable()
            .WithColumn("is_posted").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("posted_date").AsDateTimeOffset().Nullable()
            .WithColumn("created_by").AsInt64().Nullable()
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_date").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_purchase_document_number")
            .OnTable("purchase_document").WithSchema("inventory").Columns("document_type", "document_number");

        Create.Table("purchase_document_detail")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_id").AsInt64().NotNullable()
            .WithColumn("line_number").AsInt32().NotNullable()
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().Nullable()
            .WithColumn("ordered_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("received_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("invoiced_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("unit_price").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("discount_percent").AsDecimal(9, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("tax_percent").AsDecimal(9, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("line_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0);

        Create.ForeignKey("fk_purchase_detail_document")
            .FromTable("purchase_document_detail").InSchema("inventory").ForeignColumn("document_id")
            .ToTable("purchase_document").InSchema("inventory").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Table("purchase_document_post")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_id").AsInt64().NotNullable()
            .WithColumn("posting_key").AsString(100).NotNullable()
            .WithColumn("posted_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("posted_by").AsInt64().Nullable();

        Create.UniqueConstraint("uq_purchase_document_post_key")
            .OnTable("purchase_document_post").WithSchema("inventory").Columns("document_id", "posting_key");

        Create.Table("stock_ledger")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().Nullable()
            .WithColumn("movement_type").AsString(30).NotNullable()
            .WithColumn("quantity").AsDecimal(18, 4).NotNullable()
            .WithColumn("unit_cost").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("reference_type").AsString(50).NotNullable()
            .WithColumn("reference_id").AsInt64().NotNullable()
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Index("ix_stock_ledger_product").OnTable("stock_ledger").InSchema("inventory").OnColumn("product_id").Ascending();
        Create.Index("ix_stock_ledger_reference").OnTable("stock_ledger").InSchema("inventory").OnColumn("reference_type").Ascending().OnColumn("reference_id").Ascending();

        Create.Table("stock_balance")
            .InSchema("inventory")
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().NotNullable().WithDefaultValue(0)
            .WithColumn("quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("weighted_average_cost").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("updated_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.PrimaryKey("pk_stock_balance")
            .OnTable("stock_balance").WithSchema("inventory").Columns("product_id", "warehouse_id");
    }

    public override void Down()
    {
        Delete.Table("stock_balance").InSchema("inventory");
        Delete.Table("stock_ledger").InSchema("inventory");
        Delete.Table("purchase_document_post").InSchema("inventory");
        Delete.Table("purchase_document_detail").InSchema("inventory");
        Delete.Table("purchase_document").InSchema("inventory");
        Delete.Table("supplier").InSchema("inventory");
    }
}
