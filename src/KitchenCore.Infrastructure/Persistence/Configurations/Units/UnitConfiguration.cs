using KitchenCore.Domain.Units;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units", table =>
        {
            table.HasCheckConstraint(
                "CK_Units_Factor",
                "\"Factor\" IS NULL OR \"Factor\" > 0");
            table.HasCheckConstraint(
                "CK_Units_Category",
                "\"Category\" IN ('Weight', 'Volume', 'Count')");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(50)
            .UseCollation("NOCASE")
            .IsRequired();
        builder.Property(x => x.Abbreviation)
            .HasMaxLength(15)
            .UseCollation("NOCASE")
            .IsRequired();
        builder.Property(x => x.Category)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(x => x.Factor)
            .HasPrecision(25, 20);
        builder.HasIndex(x => x.Name)
            .IsUnique();
        builder.HasIndex(x => x.Abbreviation)
            .IsUnique();
    }
}