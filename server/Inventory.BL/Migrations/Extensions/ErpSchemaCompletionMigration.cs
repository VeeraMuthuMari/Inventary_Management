using FluentMigrator;

namespace Inventory.BL.Migrations.Extensions;

[Migration(202612070001)]
public sealed class ErpSchemaCompletionMigration : Migration
{
    public override void Up()
    {
        Create.Table("company")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("address").AsString(int.MaxValue).Nullable()
            .WithColumn("phone_number").AsString(30).Nullable()
            .WithColumn("email").AsString(255).Nullable()
            .WithColumn("gstin").AsString(30).Nullable()
            .WithColumn("pan").AsString(20).Nullable()
            .WithColumn("logo_url").AsString(1000).Nullable()
            .WithColumn("financial_year").AsString(20).Nullable()
            .WithColumn("currency").AsString(10).NotNullable().WithDefaultValue("INR")
            .WithColumn("tax_configuration").AsCustom("jsonb").NotNullable().WithDefaultValue("{}")
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.Table("branch")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("code").AsString(100).NotNullable()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("address").AsString(int.MaxValue).Nullable()
            .WithColumn("phone_number").AsString(30).Nullable()
            .WithColumn("email").AsString(255).Nullable()
            .WithColumn("company_id").AsInt64().Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.UniqueConstraint("uq_branch_code")
            .OnTable("branch").WithSchema("inventory").Columns("code");

        Create.Table("expense_category")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("code").AsString(100).NotNullable()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("description").AsString(int.MaxValue).Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_expense_category_code")
            .OnTable("expense_category").WithSchema("inventory").Columns("code");

        Create.Table("expense")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("expense_number").AsString(100).NotNullable()
            .WithColumn("expense_date").AsDate().NotNullable()
            .WithColumn("category_id").AsInt64().NotNullable()
            .WithColumn("branch_id").AsInt64().Nullable()
            .WithColumn("description").AsString(int.MaxValue).Nullable()
            .WithColumn("amount").AsDecimal(18, 2).NotNullable()
            .WithColumn("payment_mode").AsString(50).NotNullable()
            .WithColumn("reference_number").AsString(100).Nullable()
            .WithColumn("attachment_url").AsString(1000).Nullable()
            .WithColumn("status").AsString(30).NotNullable().WithDefaultValue("Posted")
            .WithColumn("created_by").AsInt64().Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_expense_number")
            .OnTable("expense").WithSchema("inventory").Columns("expense_number");

        Create.Table("payment")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("payment_number").AsString(100).NotNullable()
            .WithColumn("party_type").AsString(20).NotNullable()
            .WithColumn("party_id").AsInt64().NotNullable()
            .WithColumn("document_id").AsInt64().Nullable()
            .WithColumn("payment_date").AsDate().NotNullable()
            .WithColumn("payment_mode").AsString(50).NotNullable()
            .WithColumn("transaction_reference").AsString(100).Nullable()
            .WithColumn("amount").AsDecimal(18, 2).NotNullable()
            .WithColumn("remarks").AsString(int.MaxValue).Nullable()
            .WithColumn("status").AsString(30).NotNullable().WithDefaultValue("Posted")
            .WithColumn("created_by").AsInt64().Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_payment_number")
            .OnTable("payment").WithSchema("inventory").Columns("payment_number");
        Create.Index("ix_payment_party")
            .OnTable("payment").InSchema("inventory")
            .OnColumn("party_type").Ascending()
            .OnColumn("party_id").Ascending();

        Create.Table("supplier_ledger")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("supplier_id").AsInt64().NotNullable()
            .WithColumn("document_id").AsInt64().Nullable()
            .WithColumn("entry_type").AsString(30).NotNullable()
            .WithColumn("debit_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("credit_amount").AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("description").AsString(500).Nullable()
            .WithColumn("entry_date").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("role")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("code").AsString(100).NotNullable()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("description").AsString(int.MaxValue).Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("uq_role_code")
            .OnTable("role").WithSchema("inventory").Columns("code");

        Create.Table("permission")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("code").AsString(100).NotNullable()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("module").AsString(100).NotNullable()
            .WithColumn("action").AsString(30).NotNullable();

        Create.UniqueConstraint("uq_permission_code")
            .OnTable("permission").WithSchema("inventory").Columns("code");

        Create.Table("role_permission")
            .InSchema("inventory")
            .WithColumn("role_id").AsInt64().NotNullable()
            .WithColumn("permission_id").AsInt64().NotNullable();

        Create.PrimaryKey("pk_role_permission")
            .OnTable("role_permission").WithSchema("inventory").Columns("role_id", "permission_id");

        Create.Table("app_user_role")
            .InSchema("inventory")
            .WithColumn("user_id").AsInt64().NotNullable()
            .WithColumn("role_id").AsInt64().NotNullable();

        Create.PrimaryKey("pk_app_user_role")
            .OnTable("app_user_role").WithSchema("inventory").Columns("user_id", "role_id");

        Create.Table("audit_log")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("entity_type").AsString(100).NotNullable()
            .WithColumn("entity_id").AsInt64().Nullable()
            .WithColumn("action").AsString(50).NotNullable()
            .WithColumn("old_value").AsCustom("jsonb").Nullable()
            .WithColumn("new_value").AsCustom("jsonb").Nullable()
            .WithColumn("user_id").AsInt64().Nullable()
            .WithColumn("ip_address").AsString(45).Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("notification")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("title").AsString(255).NotNullable()
            .WithColumn("message").AsString(int.MaxValue).NotNullable()
            .WithColumn("notification_type").AsString(50).NotNullable()
            .WithColumn("reference_type").AsString(50).Nullable()
            .WithColumn("reference_id").AsInt64().Nullable()
            .WithColumn("user_id").AsInt64().Nullable()
            .WithColumn("is_read").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Column("contact_person").OnTable("supplier").InSchema("inventory").AsString(255).Nullable();
        Create.Column("address").OnTable("supplier").InSchema("inventory").AsString(int.MaxValue).Nullable();
        Create.Column("gstin").OnTable("supplier").InSchema("inventory").AsString(30).Nullable();
        Create.Column("updated_at").OnTable("supplier").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("created_by").OnTable("supplier").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_by").OnTable("supplier").InSchema("inventory").AsInt64().Nullable();

        Create.Column("gstin").OnTable("customer").InSchema("inventory").AsString(30).Nullable();
        Create.Column("updated_at").OnTable("customer").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("created_by").OnTable("customer").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_by").OnTable("customer").InSchema("inventory").AsInt64().Nullable();
        Create.Column("deleted_at").OnTable("customer").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("supplier_invoice_number").OnTable("purchase_document").InSchema("inventory").AsString(100).Nullable();
        Create.Column("expected_delivery_date").OnTable("purchase_document").InSchema("inventory").AsDate().Nullable();
        Create.Column("due_date").OnTable("purchase_document").InSchema("inventory").AsDate().Nullable();
        Create.Column("terms_and_conditions").OnTable("purchase_document").InSchema("inventory").AsString(int.MaxValue).Nullable();
        Create.Column("balance_amount").OnTable("purchase_document").InSchema("inventory").AsDecimal(18, 2).NotNullable().WithDefaultValue(0);
        Create.Column("cancelled_at").OnTable("purchase_document").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("cancelled_by").OnTable("purchase_document").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_by").OnTable("purchase_document").InSchema("inventory").AsInt64().Nullable();

        Create.Column("accepted_quantity").OnTable("purchase_document_detail").InSchema("inventory").AsDecimal(18, 4).NotNullable().WithDefaultValue(0);
        Create.Column("rejected_quantity").OnTable("purchase_document_detail").InSchema("inventory").AsDecimal(18, 4).NotNullable().WithDefaultValue(0);

        Create.Column("due_date").OnTable("sales_document").InSchema("inventory").AsDate().Nullable();
        Create.Column("salesperson_id").OnTable("sales_document").InSchema("inventory").AsInt64().Nullable();
        Create.Column("payment_mode").OnTable("sales_document").InSchema("inventory").AsString(50).Nullable();
        Create.Column("payment_reference").OnTable("sales_document").InSchema("inventory").AsString(100).Nullable();
        Create.Column("balance_amount").OnTable("sales_document").InSchema("inventory").AsDecimal(18, 2).NotNullable().WithDefaultValue(0);
        Create.Column("cancelled_at").OnTable("sales_document").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("cancelled_by").OnTable("sales_document").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_by").OnTable("sales_document").InSchema("inventory").AsInt64().Nullable();

        Create.Column("barcode").OnTable("product").InSchema("inventory").AsString(100).Nullable();
        Create.Column("hsn_code").OnTable("product").InSchema("inventory").AsString(100).Nullable();
        Create.Column("purchase_price").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("selling_price").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("wholesale_price").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("retail_price").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("gst_percent").OnTable("product").InSchema("inventory").AsDecimal(9, 4).Nullable();
        Create.Column("minimum_stock").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("maximum_stock").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("reorder_level").OnTable("product").InSchema("inventory").AsDecimal(18, 4).Nullable();
        Create.Column("item_image_url").OnTable("product").InSchema("inventory").AsString(1000).Nullable();

        Create.Column("branch_id").OnTable("stock_balance").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_by").OnTable("stock_balance").InSchema("inventory").AsInt64().Nullable();
        Create.Column("damaged_quantity").OnTable("stock_balance").InSchema("inventory").AsDecimal(18, 4).NotNullable().WithDefaultValue(0);
        Create.Column("expired_quantity").OnTable("stock_balance").InSchema("inventory").AsDecimal(18, 4).NotNullable().WithDefaultValue(0);

        Create.Column("deleted_at").OnTable("app_user").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("updated_at").OnTable("app_user").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("last_login_at").OnTable("app_user").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("code").OnTable("company").InSchema("inventory").AsString(100).Nullable();
        Create.Column("description").OnTable("company").InSchema("inventory").AsString(int.MaxValue).Nullable();
        Create.Column("extra_data").OnTable("company").InSchema("inventory").AsCustom("jsonb").NotNullable().WithDefaultValue("{}");
        Create.Column("created_by").OnTable("company").InSchema("inventory").AsInt64().Nullable();
        Create.Column("created_date").OnTable("company").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("updated_by").OnTable("company").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_date").OnTable("company").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("description").OnTable("branch").InSchema("inventory").AsString(int.MaxValue).Nullable();
        Create.Column("extra_data").OnTable("branch").InSchema("inventory").AsCustom("jsonb").NotNullable().WithDefaultValue("{}");
        Create.Column("created_by").OnTable("branch").InSchema("inventory").AsInt64().Nullable();
        Create.Column("created_date").OnTable("branch").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("updated_by").OnTable("branch").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_date").OnTable("branch").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("description").OnTable("customer").InSchema("inventory").AsString(int.MaxValue).Nullable();
        Create.Column("extra_data").OnTable("customer").InSchema("inventory").AsCustom("jsonb").NotNullable().WithDefaultValue("{}");
        Create.Column("updated_date").OnTable("customer").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("description").OnTable("supplier").InSchema("inventory").AsString(int.MaxValue).Nullable();
        Create.Column("extra_data").OnTable("supplier").InSchema("inventory").AsCustom("jsonb").NotNullable().WithDefaultValue("{}");
        Create.Column("updated_date").OnTable("supplier").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("extra_data").OnTable("role").InSchema("inventory").AsCustom("jsonb").NotNullable().WithDefaultValue("{}");
        Create.Column("created_by").OnTable("role").InSchema("inventory").AsInt64().Nullable();
        Create.Column("created_date").OnTable("role").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("updated_by").OnTable("role").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_date").OnTable("role").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Column("extra_data").OnTable("expense_category").InSchema("inventory").AsCustom("jsonb").NotNullable().WithDefaultValue("{}");
        Create.Column("created_by").OnTable("expense_category").InSchema("inventory").AsInt64().Nullable();
        Create.Column("created_date").OnTable("expense_category").InSchema("inventory").AsDateTimeOffset().Nullable();
        Create.Column("updated_by").OnTable("expense_category").InSchema("inventory").AsInt64().Nullable();
        Create.Column("updated_date").OnTable("expense_category").InSchema("inventory").AsDateTimeOffset().Nullable();

        Create.Index("ix_purchase_document_supplier")
            .OnTable("purchase_document").InSchema("inventory").OnColumn("supplier_id").Ascending();
        Create.Index("ix_purchase_document_date")
            .OnTable("purchase_document").InSchema("inventory").OnColumn("document_date").Ascending();
        Create.Index("ix_sales_document_customer")
            .OnTable("sales_document").InSchema("inventory").OnColumn("customer_id").Ascending();
        Create.Index("ix_sales_document_date")
            .OnTable("sales_document").InSchema("inventory").OnColumn("document_date").Ascending();
        Create.Index("ix_stock_ledger_warehouse")
            .OnTable("stock_ledger").InSchema("inventory").OnColumn("warehouse_id").Ascending();
        Create.Index("ix_stock_balance_warehouse")
            .OnTable("stock_balance").InSchema("inventory").OnColumn("warehouse_id").Ascending();
        Create.Index("ix_audit_log_entity")
            .OnTable("audit_log").InSchema("inventory")
            .OnColumn("entity_type").Ascending()
            .OnColumn("entity_id").Ascending();
        Create.Index("ix_notification_unread")
            .OnTable("notification").InSchema("inventory")
            .OnColumn("user_id").Ascending()
            .OnColumn("is_read").Ascending();
    }

    public override void Down()
    {
        Delete.Column("updated_date").FromTable("expense_category").InSchema("inventory");
        Delete.Column("updated_by").FromTable("expense_category").InSchema("inventory");
        Delete.Column("created_date").FromTable("expense_category").InSchema("inventory");
        Delete.Column("created_by").FromTable("expense_category").InSchema("inventory");
        Delete.Column("extra_data").FromTable("expense_category").InSchema("inventory");

        Delete.Column("updated_date").FromTable("role").InSchema("inventory");
        Delete.Column("updated_by").FromTable("role").InSchema("inventory");
        Delete.Column("created_date").FromTable("role").InSchema("inventory");
        Delete.Column("created_by").FromTable("role").InSchema("inventory");
        Delete.Column("extra_data").FromTable("role").InSchema("inventory");

        Delete.Column("updated_date").FromTable("supplier").InSchema("inventory");
        Delete.Column("extra_data").FromTable("supplier").InSchema("inventory");
        Delete.Column("description").FromTable("supplier").InSchema("inventory");

        Delete.Column("updated_date").FromTable("customer").InSchema("inventory");
        Delete.Column("extra_data").FromTable("customer").InSchema("inventory");
        Delete.Column("description").FromTable("customer").InSchema("inventory");

        Delete.Column("updated_date").FromTable("branch").InSchema("inventory");
        Delete.Column("updated_by").FromTable("branch").InSchema("inventory");
        Delete.Column("created_date").FromTable("branch").InSchema("inventory");
        Delete.Column("created_by").FromTable("branch").InSchema("inventory");
        Delete.Column("extra_data").FromTable("branch").InSchema("inventory");
        Delete.Column("description").FromTable("branch").InSchema("inventory");

        Delete.Column("updated_date").FromTable("company").InSchema("inventory");
        Delete.Column("updated_by").FromTable("company").InSchema("inventory");
        Delete.Column("created_date").FromTable("company").InSchema("inventory");
        Delete.Column("created_by").FromTable("company").InSchema("inventory");
        Delete.Column("extra_data").FromTable("company").InSchema("inventory");
        Delete.Column("description").FromTable("company").InSchema("inventory");
        Delete.Column("code").FromTable("company").InSchema("inventory");

        Delete.Index("ix_notification_unread").OnTable("notification").InSchema("inventory");
        Delete.Index("ix_audit_log_entity").OnTable("audit_log").InSchema("inventory");
        Delete.Index("ix_stock_balance_warehouse").OnTable("stock_balance").InSchema("inventory");
        Delete.Index("ix_stock_ledger_warehouse").OnTable("stock_ledger").InSchema("inventory");
        Delete.Index("ix_sales_document_date").OnTable("sales_document").InSchema("inventory");
        Delete.Index("ix_sales_document_customer").OnTable("sales_document").InSchema("inventory");
        Delete.Index("ix_purchase_document_date").OnTable("purchase_document").InSchema("inventory");
        Delete.Index("ix_purchase_document_supplier").OnTable("purchase_document").InSchema("inventory");

        Delete.Column("last_login_at").FromTable("app_user").InSchema("inventory");
        Delete.Column("updated_at").FromTable("app_user").InSchema("inventory");
        Delete.Column("deleted_at").FromTable("app_user").InSchema("inventory");

        Delete.Column("expired_quantity").FromTable("stock_balance").InSchema("inventory");
        Delete.Column("damaged_quantity").FromTable("stock_balance").InSchema("inventory");
        Delete.Column("updated_by").FromTable("stock_balance").InSchema("inventory");
        Delete.Column("branch_id").FromTable("stock_balance").InSchema("inventory");

        Delete.Column("item_image_url").FromTable("product").InSchema("inventory");
        Delete.Column("reorder_level").FromTable("product").InSchema("inventory");
        Delete.Column("maximum_stock").FromTable("product").InSchema("inventory");
        Delete.Column("minimum_stock").FromTable("product").InSchema("inventory");
        Delete.Column("gst_percent").FromTable("product").InSchema("inventory");
        Delete.Column("retail_price").FromTable("product").InSchema("inventory");
        Delete.Column("wholesale_price").FromTable("product").InSchema("inventory");
        Delete.Column("selling_price").FromTable("product").InSchema("inventory");
        Delete.Column("purchase_price").FromTable("product").InSchema("inventory");
        Delete.Column("hsn_code").FromTable("product").InSchema("inventory");
        Delete.Column("barcode").FromTable("product").InSchema("inventory");

        Delete.Column("updated_by").FromTable("sales_document").InSchema("inventory");
        Delete.Column("cancelled_by").FromTable("sales_document").InSchema("inventory");
        Delete.Column("cancelled_at").FromTable("sales_document").InSchema("inventory");
        Delete.Column("balance_amount").FromTable("sales_document").InSchema("inventory");
        Delete.Column("payment_reference").FromTable("sales_document").InSchema("inventory");
        Delete.Column("payment_mode").FromTable("sales_document").InSchema("inventory");
        Delete.Column("salesperson_id").FromTable("sales_document").InSchema("inventory");
        Delete.Column("due_date").FromTable("sales_document").InSchema("inventory");

        Delete.Column("rejected_quantity").FromTable("purchase_document_detail").InSchema("inventory");
        Delete.Column("accepted_quantity").FromTable("purchase_document_detail").InSchema("inventory");

        Delete.Column("updated_by").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("cancelled_by").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("cancelled_at").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("balance_amount").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("terms_and_conditions").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("due_date").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("expected_delivery_date").FromTable("purchase_document").InSchema("inventory");
        Delete.Column("supplier_invoice_number").FromTable("purchase_document").InSchema("inventory");

        Delete.Column("deleted_at").FromTable("customer").InSchema("inventory");
        Delete.Column("updated_by").FromTable("customer").InSchema("inventory");
        Delete.Column("created_by").FromTable("customer").InSchema("inventory");
        Delete.Column("updated_at").FromTable("customer").InSchema("inventory");
        Delete.Column("gstin").FromTable("customer").InSchema("inventory");

        Delete.Column("updated_by").FromTable("supplier").InSchema("inventory");
        Delete.Column("created_by").FromTable("supplier").InSchema("inventory");
        Delete.Column("updated_at").FromTable("supplier").InSchema("inventory");
        Delete.Column("gstin").FromTable("supplier").InSchema("inventory");
        Delete.Column("address").FromTable("supplier").InSchema("inventory");
        Delete.Column("contact_person").FromTable("supplier").InSchema("inventory");

        Delete.Table("notification").InSchema("inventory");
        Delete.Table("audit_log").InSchema("inventory");
        Delete.Table("app_user_role").InSchema("inventory");
        Delete.Table("role_permission").InSchema("inventory");
        Delete.Table("permission").InSchema("inventory");
        Delete.Table("role").InSchema("inventory");
        Delete.Table("supplier_ledger").InSchema("inventory");
        Delete.Table("payment").InSchema("inventory");
        Delete.Table("expense").InSchema("inventory");
        Delete.Table("expense_category").InSchema("inventory");
        Delete.Table("branch").InSchema("inventory");
        Delete.Table("company").InSchema("inventory");
    }
}
