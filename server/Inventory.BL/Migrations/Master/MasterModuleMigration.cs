using FluentMigrator;

namespace Inventory.BL.Migrations.Master;

[Migration(202611270002)]
public sealed class MasterModuleMigration : Migration
{
    private static readonly string[] Tables =
    [
        "category", "sub_category", "product", "product_group", "brand", "unit",
        "unit_conversion", "hsn_sac", "tax", "price_list", "discount",
        "warehouse", "location", "rack", "bin", "stock_category", "stock_type",
        "country", "state", "city", "currency", "payment_mode", "tax_configuration",
        "document_type"
    ];

    public override void Up()
    {
        foreach (var table in Tables)
        {
            Create.Table(table)
                .InSchema("inventory")
                .WithColumn("id").AsInt64().PrimaryKey().Identity()
                .WithColumn("code").AsString(100).NotNullable()
                .WithColumn("name").AsString(255).NotNullable()
                .WithColumn("description").AsString(int.MaxValue).Nullable()
                .WithColumn("extra_data").AsCustom("jsonb").NotNullable().WithDefaultValue("{}")
                .WithColumn("created_by").AsInt64().Nullable()
                .WithColumn("created_date").AsDateTimeOffset().NotNullable()
                    .WithDefault(SystemMethods.CurrentUTCDateTime)
                .WithColumn("updated_by").AsInt64().Nullable()
                .WithColumn("updated_date").AsDateTimeOffset().Nullable()
                .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

            Create.UniqueConstraint($"uq_{table}_code")
                .OnTable(table).WithSchema("inventory").Columns("code");
            Create.Index($"ix_{table}_name")
                .OnTable(table).InSchema("inventory").OnColumn("name").Ascending()
                .WithOptions().NonClustered();
            Create.Index($"ix_{table}_active")
                .OnTable(table).InSchema("inventory").OnColumn("is_active").Ascending()
                .WithOptions().NonClustered();
        }
    }

    public override void Down()
    {
        foreach (var table in Tables.Reverse())
            Delete.Table(table).InSchema("inventory");
    }
}
