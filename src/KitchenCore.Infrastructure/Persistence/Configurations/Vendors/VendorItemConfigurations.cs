using KitchenCore.Domain.Vendors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class VendorItemConfiguration : IEntityTypeConfiguration<VendorItem>
{
    public void Configure(EntityTypeBuilder<VendorItem> builder)
    {
        builder.ToTable("VendorItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Sku)
            .IsRequired()
            .HasMaxLength(100)
            .UseCollation("NOCASE");
        builder.Property(x => x.Description)
            .HasMaxLength(500);
        builder.Property(x => x.PackSize)
            .HasPrecision(18, 6);
        builder.Property(x => x.MostRecentPrice)
            .HasPrecision(12, 2);

        builder.HasIndex(x => new { x.VendorId, x.Sku })
            .IsUnique();
        
        builder.HasOne(x => x.Vendor)
            .WithMany(v => v.VendorItems)
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.InventoryItem)
            .WithMany()
            .HasForeignKey(x => x.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PackUnit)
            .WithMany()
            .HasForeignKey(x => x.PackUnitId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Conversions)
            .WithOne(c => c.VendorItem)
            .HasForeignKey(c => c.VendorItemId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Navigation(x => x.Conversions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}