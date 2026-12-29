using System.Xml.Serialization;
using KitchenCore.Domain.Vendors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace KitchenCore.Infrastructure.Persistence.Configurations.Vendors;

public sealed class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("Vendors");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired()
            .UseCollation("NOCASE");
        builder.HasIndex(x => x.Name)
            .IsUnique();
        builder.Property(x => x.AccountNumber)
            .HasMaxLength(100);
        builder.Property(x => x.Notes)
            .HasMaxLength(2000);
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
        
        builder.HasMany(x => x.Purchases)
            .WithOne(p => p.Vendor)
            .HasForeignKey(p => p.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.VendorItems)
            .WithOne(vi => vi.Vendor)
            .HasForeignKey(vi => vi.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Contacts)
            .WithOne(c => c.Vendor)
            .HasForeignKey(c => c.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Navigation(x => x.Purchases)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.VendorItems)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Contacts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

    }
}