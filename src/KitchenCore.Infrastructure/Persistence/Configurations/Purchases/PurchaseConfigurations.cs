using KitchenCore.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("Purchases", table =>
        {
            table.HasCheckConstraint(
                "CK_Purchases_SalesTax",
                "\"SalesTax\" IS NULL OR \"SalesTax\" >= 0");
            table.HasCheckConstraint(
                "CK_Purchases_FuelCharge",
                "\"FuelCharge\" IS NULL OR \"FuelCharge\" >= 0");
            table.HasCheckConstraint(
                "CK_Purchases_InvoiceTotal",
                "\"InvoiceTotal\" >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(100)
            .UseCollation("NOCASE");
        builder.Property(x => x.SalesTax)
            .HasPrecision(12, 2);
        builder.Property(x => x.FuelCharge)
            .HasPrecision(12, 2);
        builder.Property(x => x.InvoiceTotal)
            .HasPrecision(12, 2);
        builder.Property(x => x.ItemCount);

        builder.HasIndex(x => new
        {
            x.VendorId,
            x.InvoiceNumber
        }).IsUnique();

        builder.HasOne(x => x.Vendor)
            .WithMany(v => v.Purchases)
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Items)
            .WithOne(pi => pi.Purchase)
            .HasForeignKey(pi => pi.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Navigation(x => x.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}