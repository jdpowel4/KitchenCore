using KitchenCore.Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class RecipeTagConfigurations : IEntityTypeConfiguration<RecipeTag>
{
    public void Configure(EntityTypeBuilder<RecipeTag> builder)
    {
        builder.ToTable("RecipeTags");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50)
            .UseCollation("NOCASE");
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.HasIndex(x => x.Name)
            .IsUnique();
    }
}