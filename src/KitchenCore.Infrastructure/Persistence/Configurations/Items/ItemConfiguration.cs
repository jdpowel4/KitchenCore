using KitchenCore.Domain.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations.Items;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired()
            .UseCollation("NOCASE");
        builder.HasIndex(x => x.Name)
            .IsUnique();
        builder.Property(x => x.Sku)
            .HasMaxLength(50)
            .UseCollation("NOCASE");
        builder.HasIndex(x => x.Sku)
            .IsUnique()
            .HasFilter("\"Sku\" IS NOT NULL");
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
        builder.Property(x => x.ItemType)
            .IsRequired();
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.Property(x => x.UpdatedAt)
            .IsRequired();
    }
}