using KitchenCore.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations.Inventory;

public sealed class InventoryLocationConfiguration : IEntityTypeConfiguration<InventoryLocation>
{
    public void Configure(EntityTypeBuilder<InventoryLocation> builder)
    {
        builder.ToTable("InventoryLocations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired()
            .UseCollation("NOCASE");
        builder.HasIndex(x => x.Name)
            .IsUnique();
        builder.Property(x => x.SortOrder)
            .IsRequired();
        builder.Property(x => x.IsActive)
            .IsRequired();
    }
}