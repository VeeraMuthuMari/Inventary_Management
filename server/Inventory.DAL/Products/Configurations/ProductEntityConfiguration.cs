using System.Text.Json;
using Inventory.Core.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Inventory.DAL.Products.Configurations;

public sealed class ProductEntityConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    private static readonly ValueConverter<Dictionary<string, object?>, string> ExtraDataConverter = new(
        value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
        value => JsonSerializer.Deserialize<Dictionary<string, object?>>(value, (JsonSerializerOptions?)null) ?? new());

    private static readonly ValueComparer<Dictionary<string, object?>> ExtraDataComparer = new(
        (left, right) => JsonSerializer.Serialize(left, (JsonSerializerOptions?)null) ==
                         JsonSerializer.Serialize(right, (JsonSerializerOptions?)null),
        value => value == null ? 0 : JsonSerializer.Serialize(value, (JsonSerializerOptions?)null).GetHashCode(),
        value => value == null
            ? new()
            : JsonSerializer.Deserialize<Dictionary<string, object?>>(
                JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                (JsonSerializerOptions?)null) ?? new());

    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.ToTable("product", "inventory");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(product => product.Code).HasColumnName("code").HasMaxLength(100).IsRequired();
        builder.Property(product => product.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(product => product.Description).HasColumnName("description");
        var extraData = builder.Property(product => product.ExtraData)
            .HasColumnName("extra_data")
            .HasColumnType("jsonb")
            .HasConversion(ExtraDataConverter);
        extraData.Metadata.SetValueComparer(ExtraDataComparer);
        builder.Property(product => product.CreatedBy).HasColumnName("created_by");
        builder.Property(product => product.CreatedDate).HasColumnName("created_date").HasColumnType("timestamp with time zone");
        builder.Property(product => product.UpdatedBy).HasColumnName("updated_by");
        builder.Property(product => product.UpdatedDate).HasColumnName("updated_date").HasColumnType("timestamp with time zone");
        builder.Property(product => product.IsActive).HasColumnName("is_active");
        builder.HasIndex(product => product.Code).IsUnique().HasDatabaseName("uq_product_code");
    }
}
