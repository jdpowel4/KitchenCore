using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Inventory;

public sealed class InventoryTransaction : AuditableEntity
{
    public int EventId { get; private set; }
    public int LotId { get; private set; }
    public string TransactionType { get; private set; }
    public decimal QuantityChanged { get; private set; }

    public InventoryEvent Event { get; private set; } = null!;
    public InventoryLot Lot { get; private set; } = null!;

    public InventoryTransaction(
        int eventId,
        int lotId,
        string transactionType,
        decimal quantityChanged)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(eventId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lotId);
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionType);

        if (quantityChanged == 0)
            throw new ArgumentOutOfRangeException(nameof(quantityChanged));
        
        EventId = eventId;
        LotId = lotId;
        TransactionType = transactionType;
        QuantityChanged = quantityChanged;
    }

    private InventoryTransaction()
    {
        TransactionType = string.Empty;
    }
}