using KitchenCore.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KitchenCore.Infrastructure.Persistence.Configurations;

public sealed class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
{
    public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
    {
        builder.ToTable("InventoryTransactions", table =>
        {
            table.HasCheckConstraint(
                "CK_InventoryTransactions_QuantityChanged",
                "\"QuantityChanged\" != 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.TransactionType)
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(x => x.QuantityChanged)
            .HasPrecision(18, 6)
            .IsRequired();
        builder.HasOne(x => x.Event)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Lot)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.LotId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.EventId);
        builder.HasIndex(x => x.LotId);
    }
}