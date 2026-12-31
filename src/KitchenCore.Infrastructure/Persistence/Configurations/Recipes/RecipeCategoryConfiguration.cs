using KitchenCore.Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class RecipeCategoryConfiguration : IEntityTypeConfiguration<RecipeCategory>
{
    public void Configure(EntityTypeBuilder<RecipeCategory> builder)
    {
        builder.ToTable("RecipeCategories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .UseCollation("NOCASE")
            .IsRequired();
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.HasMany(x => x.Recipes)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(x => x.Recipes)
            .HasField("_recipes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(x => x.Name)
            .IsUnique();
    }
}