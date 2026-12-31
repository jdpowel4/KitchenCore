using KitchenCore.Domain.Common;
using KitchenCore.Domain.Purchases;

namespace KitchenCore.Domain.Inventory;

public sealed class InventoryLot : AuditableEntity
{
    public int EventId { get; private set; }
    public int InventoryItemId { get; private set; }
    public int? PurchaseItemId { get; private set; }
    public int? InventoryLocationId { get; private set; }

    public decimal OriginalBaseQuantity { get; private set; }
    public decimal RemainingBaseQuantity { get; private set; }
    public decimal BaseUnitCost { get; private set; }

    public InventoryEvent Event { get; private set; } = null!;
    public InventoryItem InventoryItem { get; private set; } = null!;
    public PurchaseItem? PurchaseItem { get; private set; }
    public InventoryLocation? Location { get; private set; }

    private readonly List<InventoryTransaction> _transactions = [];
    public IReadOnlyCollection<InventoryTransaction> Transactions => _transactions;

    public InventoryLot(
        int eventId,
        int inventoryItemId,
        decimal originalBaseQty,
        decimal baseUnitCost,
        int? purchaseItemId = null,
        int? inventoryLocationId = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(eventId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inventoryItemId);
        if (purchaseItemId.HasValue && purchaseItemId.Value <=0)
            throw new ArgumentOutOfRangeException(nameof(purchaseItemId));
        if (inventoryLocationId.HasValue && inventoryLocationId.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(inventoryLocationId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(originalBaseQty);
        ArgumentOutOfRangeException.ThrowIfNegative(baseUnitCost);

        EventId = eventId;
        InventoryItemId = inventoryItemId;
        PurchaseItemId = purchaseItemId;
        InventoryLocationId = inventoryLocationId;

        OriginalBaseQuantity = originalBaseQty;
        RemainingBaseQuantity = originalBaseQty;
        BaseUnitCost = baseUnitCost;
    }

    private InventoryLot() { }
}