using KitchenCore.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations.Inventory;

public sealed class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("InventoryItems", table =>
        {
            table.HasCheckConstraint(
                "CK_InventoryItems_UsableFactor",
                "\"UsableFactor\" > 0 AND \"UsableFactor\" <= 1");
        });
        builder.HasKey(x => x.ItemId);
        builder.HasOne(x => x.Item)
            .WithOne()
            .HasForeignKey<InventoryItem>(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.BaseUnit)
            .WithMany()
            .HasForeignKey(x => x.BaseUnitId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Location)
            .WithMany()
            .HasForeignKey(x => x.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.UsableFactor)
            .HasPrecision(21, 20)
            .IsRequired();
        builder.HasIndex(x => x.CategoryId);
        builder.HasIndex(x => x.BaseUnitId);
        builder.HasIndex(x => x.LocationId);
    }
}