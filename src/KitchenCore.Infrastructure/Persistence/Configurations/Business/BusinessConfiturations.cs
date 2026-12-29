using KitchenCore.Domain.Business;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class BusinessConfigurations : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.ToTable("Business", table =>
        {
            table.HasCheckConstraint(
                "CK_Businesses_SalesTaxRate",
                "\"SalesTaxRate\" IS NULL OR (\"SalesTaxRate\" >= 0 AND \"SalesTaxRate\" <= 1)"
            );
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LegalName)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(x => x.DbaName)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(x => x.Phone)
            .IsRequired()
            .HasMaxLength(30);
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(254);
        builder.Property(x => x.Website)
            .HasMaxLength(2048);
        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(x => x.Address2)
            .HasMaxLength(100);
        builder.Property(x => x.City)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.State)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.ZipCode)
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(x => x.Country)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.LogoPath)
            .HasMaxLength(500);
        builder.Property(x => x.SalesTaxRate)
            .HasPrecision(9, 6);
    }
}