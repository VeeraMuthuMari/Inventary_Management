using FluentMigrator;

namespace Inventory.BL.Migrations.Auth;

[Migration(202611270006)]
public sealed class AuthModuleMigration : Migration
{
    public override void Up()
    {
        Create.Table("app_user")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("username").AsString(100).NotNullable()
            .WithColumn("display_name").AsString(255).NotNullable()
            .WithColumn("password_hash").AsString(512).NotNullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("created_at").AsDateTimeOffset().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("uq_app_user_username")
            .OnTable("app_user").WithSchema("inventory").Columns("username");

        Create.Table("refresh_token")
            .InSchema("inventory")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("user_id").AsInt64().NotNullable()
            .WithColumn("session_id").AsGuid().NotNullable()
            .WithColumn("token_hash").AsString(64).NotNullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("expires_at").AsDateTimeOffset().NotNullable()
            .WithColumn("revoked_at").AsDateTimeOffset().Nullable();

        Create.UniqueConstraint("uq_refresh_token_hash")
            .OnTable("refresh_token").WithSchema("inventory").Columns("token_hash");
        Create.Index("ix_refresh_token_user_session")
            .OnTable("refresh_token").InSchema("inventory")
            .OnColumn("user_id").Ascending()
            .OnColumn("session_id").Ascending();

        Create.ForeignKey("fk_refresh_token_user")
            .FromTable("refresh_token").InSchema("inventory").ForeignColumn("user_id")
            .ToTable("app_user").InSchema("inventory").PrimaryColumn("id")
            .OnDelete(System.Data.Rule.Cascade);
    }

    public override void Down()
    {
        Delete.Table("refresh_token").InSchema("inventory");
        Delete.Table("app_user").InSchema("inventory");
    }
}
