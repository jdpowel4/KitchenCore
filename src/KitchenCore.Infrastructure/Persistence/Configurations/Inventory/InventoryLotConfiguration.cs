using KitchenCore.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class InventoryLotConfiguration : IEntityTypeConfiguration<InventoryLot>
{
    public void Configure(EntityTypeBuilder<InventoryLot> builder)
    {
        builder.ToTable("InventoryLots", table =>
        {
            table.HasCheckConstraint(
                "CK_InventoryLots_OriginalBaseQuantity",
                "\"OriginalBaseQuantity\" > 0");

            table.HasCheckConstraint(
                "CK_InventoryLots_RemainingBaseQuantity",
                "\"RemainingBaseQuantity\" >= 0 AND \"RemainingBaseQuantity\" <= \"OriginalBaseQuantity\"");

            table.HasCheckConstraint(
                "CK_InventoryLots_BaseUnitCost",
                "\"BaseUnitCost\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OriginalBaseQuantity)
            .HasPrecision(18, 6)
            .IsRequired();
        builder.Property(x => x.RemainingBaseQuantity)
            .HasPrecision(18, 6)
            .IsRequired();
        builder.Property(x => x.BaseUnitCost)
            .HasPrecision(25, 20)
            .IsRequired();
        builder.HasOne(x => x.Event)
            .WithMany(x => x.Lots)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.InventoryItem)
            .WithMany()
            .HasForeignKey(x => x.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PurchaseItem)
            .WithMany()
            .HasForeignKey(x => x.PurchaseItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Location)
            .WithMany()
            .HasForeignKey(x => x.InventoryLocationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Transactions)
            .WithOne(x => x.Lot)
            .HasForeignKey(x => x.LotId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.InventoryItemId);
        builder.HasIndex(x => x.InventoryLocationId);
        builder.HasIndex(x => x.PurchaseItemId);
        builder.Navigation(x => x.Transactions)
            .HasField("_transactions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}