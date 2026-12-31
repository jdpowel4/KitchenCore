using KitchenCore.Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class RecipeComponentConfiguration : IEntityTypeConfiguration<RecipeComponent>
{
    public void Configure(EntityTypeBuilder<RecipeComponent> builder)
    {
        builder.ToTable("RecipeComponents", table =>
        {
            table.HasCheckConstraint(
                "CK_RecipeComponents_Quantity",
                "\"Quantity\" >= 0");
            table.HasCheckConstraint(
                "CK_RecipeComponents_SortOrder",
                "\"SortOrder\" IS NULL OR \"SortOrder\" >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Quantity)
            .HasPrecision(18, 6)
            .IsRequired();
        builder.Property(x => x.PreInstructions)
            .HasMaxLength(2000);
        builder.Property(x => x.PostInstructions)
            .HasMaxLength(2000);
        builder.Property(x => x.SortOrder);
        builder.HasOne(x => x.Recipe)
            .WithMany(x => x.Components)
            .HasForeignKey(x => x.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Item)
            .WithMany()
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Unit)
            .WithMany()
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.RecipeId);
        builder.HasIndex(x => x.ItemId);
    }
}