using KitchenCore.Domain.Items;
using KitchenCore.Domain.Units;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations.Units;

public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(x => x.Abbreviation)
            .HasMaxLength(15)
            .IsRequired();
        builder.Property(x => x.Category)
            .IsRequired();
        builder.Property(x => x.Factor)
            .HasPrecision(25, 20);
    }
}