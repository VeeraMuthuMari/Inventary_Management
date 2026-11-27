using FluentMigrator;

namespace Inventory.BL.Migrations.Sales;

[Migration(202611270004)]
public sealed class SalesModuleMigration : Migration
{
    public override void Up()
    {
        Create.Table("customer")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("code").AsString(100).NotNullable()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("customer_type").AsString(50).NotNullable().WithDefaultValue("Customer")
            .WithColumn("mobile_number").AsString(30).Nullable()
            .WithColumn("email").AsString(255).Nullable()
            .WithColumn("address").AsString(int.MaxValue).Nullable()
            .WithColumn("tax_number").AsString(100).Nullable()
            .WithColumn("credit_limit").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("opening_balance").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("payment_terms").AsString(255).Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("uq_customer_code")
            .OnTable("customer").WithSchema("inventory").Columns("code");

        Create.Table("sales_document")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_type").AsString(50).NotNullable()
            .WithColumn("document_number").AsString(100).NotNullable()
            .WithColumn("document_date").AsDate().NotNullable()
            .WithColumn("customer_id").AsInt64().Nullable()
            .WithColumn("reference_document_id").AsInt64().Nullable()
            .WithColumn("branch_id").AsInt64().Nullable()
            .WithColumn("warehouse_id").AsInt64().Nullable()
            .WithColumn("status").AsString(30).NotNullable().WithDefaultValue("Draft")
            .WithColumn("subtotal").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("discount_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("tax_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("additional_charges").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("grand_total").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("received_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("notes").AsString(int.MaxValue).Nullable()
            .WithColumn("is_posted").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("posted_date").AsDateTimeOffset().Nullable()
            .WithColumn("created_by").AsInt64().Nullable()
            .WithColumn("created_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_date").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_sales_document_number")
            .OnTable("sales_document").WithSchema("inventory").Columns("document_type", "document_number");

        Create.Table("sales_document_detail")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_id").AsInt64().NotNullable()
            .WithColumn("line_number").AsInt32().NotNullable()
            .WithColumn("product_id").AsInt64().NotNullable()
            .WithColumn("warehouse_id").AsInt64().Nullable()
            .WithColumn("ordered_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("delivered_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("invoiced_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("returned_quantity").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("unit_price").AsDecimal(18, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("discount_percent").AsDecimal(9, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("tax_percent").AsDecimal(9, 4).NotNullable().WithDefaultValue(0)
            .WithColumn("line_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0);

        Create.ForeignKey("fk_sales_detail_document")
            .FromTable("sales_document_detail").InSchema("inventory").ForeignColumn("document_id")
            .ToTable("sales_document").InSchema("inventory").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);

        Create.Table("sales_document_post")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("document_id").AsInt64().NotNullable()
            .WithColumn("posting_key").AsString(100).NotNullable()
            .WithColumn("posted_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("uq_sales_document_post_key")
            .OnTable("sales_document_post").WithSchema("inventory").Columns("document_id", "posting_key");

        Create.Table("customer_ledger")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("customer_id").AsInt64().NotNullable()
            .WithColumn("document_id").AsInt64().Nullable()
            .WithColumn("entry_type").AsString(30).NotNullable()
            .WithColumn("debit_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("credit_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("description").AsString(500).Nullable()
            .WithColumn("entry_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Index("ix_customer_ledger_customer")
            .OnTable("customer_ledger").InSchema("inventory").OnColumn("customer_id").Ascending();
    }

    public override void Down()
    {
        Delete.Table("customer_ledger").InSchema("inventory");
        Delete.Table("sales_document_post").InSchema("inventory");
        Delete.Table("sales_document_detail").InSchema("inventory");
        Delete.Table("sales_document").InSchema("inventory");
        Delete.Table("customer").InSchema("inventory");
    }
}
