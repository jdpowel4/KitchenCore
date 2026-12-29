using KitchenCore.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class PurchaseItemConfigure : IEntityTypeConfiguration<PurchaseItem>
{
    public void Configure(EntityTypeBuilder<PurchaseItem> builder)
    {
        builder.ToTable("PurchaseItems");

        builder.HasKey(pi => pi.Id);

        builder.Property(pi => pi.Quantity)
            .HasPrecision(18, 6);
        builder.Property(pi => pi.ExtendedCost)
            .HasPrecision(18, 6);
        builder.Property(pi => pi.CountUnitCost)
            .HasPrecision(25, 12);
        
        builder.HasOne(pi => pi.Purchase)
            .WithMany(p => p.Items)
            .HasForeignKey(pi => pi.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(pi => pi.VendorItem)
            .WithMany()
            .HasForeignKey(pi => pi.VendorItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(pi => pi.PurchaseUnit)
            .WithMany()
            .HasForeignKey(pi => pi.PurchaseUnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}