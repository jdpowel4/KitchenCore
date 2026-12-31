using KitchenCore.Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipes");
        builder.HasKey(x => x.ItemId);
        builder.Property(x => x.Description)
            .HasMaxLength(2500);
        builder.Property(x => x.YieldQuantity)
            .HasPrecision(18, 6)
            .IsRequired();
        builder.Property(x => x.ServingQuantity)
            .HasPrecision(18, 6)
            .IsRequired();
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.Property(x => x.IsLocked)
            .IsRequired();
        builder.HasOne(x => x.Item)
            .WithOne()
            .HasForeignKey<Recipe>(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ServingUnit)
            .WithMany()
            .HasForeignKey(x => x.ServingUnitId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.YieldUnit)
            .WithMany()
            .HasForeignKey(x => x.YieldUnitId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Tags)
            .WithMany(x => x.Recipes)
            .UsingEntity<Dictionary<string, object>>(
                "RecipeTagAssignments",
                right => right.HasOne<RecipeTag>()
                    .WithMany()
                    .HasForeignKey("RecipeTagId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Recipe>()
                    .WithMany()
                    .HasForeignKey("RecipeId")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("RecipeTagAssignments");

                    join.HasKey("RecipeId", "RecipeTagId");

                    join.HasIndex("RecipeTagId");
                });
        builder.Navigation(x => x.Components)
            .HasField("_components")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Tags)
            .HasField("_tags")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}