using KitchenCore.Domain.Common;
using KitchenCore.Domain.Units;
using KitchenCore.Domain.Vendors;

namespace KitchenCore.Domain.Purchases;

public sealed class PurchaseItem : Entity
{
    public int PurchaseId { get; private set; }
    public int VendorItemId { get; private set; }
    public int PurchaseUnitId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal ExtendedCost { get; private set; } 
    public decimal? CountUnitCost { get; private set; }   
    
    public Purchase Purchase { get; private set; } = null!;
    public VendorItem VendorItem { get; private set; } = null!;
    public Unit PurchaseUnit { get; private set; } = null!;

    public PurchaseItem(
        int purchaseId,
        int vendorItemId,
        int purchaseUnitId,
        decimal quantity,
        decimal extendedCost,
        decimal? countUnitCost = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(purchaseId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vendorItemId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(purchaseUnitId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(extendedCost);

        PurchaseId = purchaseId; 
        VendorItemId = vendorItemId;
        PurchaseUnitId = purchaseUnitId;
        Quantity = quantity;
        ExtendedCost = extendedCost;
        CountUnitCost = countUnitCost;

    }

    private PurchaseItem() { }


}   