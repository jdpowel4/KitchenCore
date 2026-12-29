using KitchenCore.Domain.Vendors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class VendorContactConfiguration : IEntityTypeConfiguration<VendorContact>
{
    public void Configure(EntityTypeBuilder<VendorContact> builder)
    {
        builder.ToTable("VendorContacts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);
        builder.Property(x => x.JobTitle)
            .HasMaxLength(100);
        builder.Property(x => x.Phone)
            .HasMaxLength(30);
        builder.Property(x => x.Email)
            .HasMaxLength(254);
        builder.Property(x => x.IsPrimary)
            .IsRequired()
            .HasDefaultValue(false);
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
        
        builder.HasOne(x => x.Vendor)
            .WithMany(v => v.Contacts)
            .HasForeignKey(x => x.VendorId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(x => x.VendorId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = 1 AND \"IsActive\" = 1");
    }
}