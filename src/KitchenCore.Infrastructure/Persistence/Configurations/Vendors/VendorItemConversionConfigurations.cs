using KitchenCore.Domain.Vendors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class VendorItemConversionConfiguration : IEntityTypeConfiguration<VendorItemConversion>
{
    public void Configure(EntityTypeBuilder<VendorItemConversion> builder)
    {
        builder.ToTable("VendorItemConversions", table =>
        {
            table.HasCheckConstraint(
                "CK_VendorItemConversions_Multiplier",
                "\"Multiplier\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Multiplier)
            .IsRequired()
            .HasPrecision(18, 8);
            
        builder.HasIndex(x => new 
        {
            x.VendorItemId,
            x.SourceUnitId,
            x.TargetUnitId
        }).IsUnique();
        
        builder.HasOne(x => x.VendorItem)
            .WithMany(vi => vi.Conversions)
            .HasForeignKey(x => x.VendorItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SourceUnit)
            .WithMany()
            .HasForeignKey(x => x.SourceUnitId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.TargetUnit)
            .WithMany()
            .HasForeignKey(x => x.TargetUnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}