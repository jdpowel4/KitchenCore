using KitchenCore.Domain.Common;
using KitchenCore.Domain.Inventory;
using KitchenCore.Domain.Units;

namespace KitchenCore.Domain.Vendors;

public sealed class VendorItem : AuditableEntity
{
    public int VendorId { get; private set; }
    public int? InventoryItemId { get; private set; }
    public string Sku { get; private set; }
    public string? Description { get; private set; }
    public decimal PackSize { get; private set; }
    public int PackUnitId { get; private set; }
    public decimal MostRecentPrice { get; private set; }

    public Vendor Vendor { get; private set; } = null!;
    public InventoryItem? InventoryItem { get; private set; }
    public Unit PackUnit { get; private set; } = null!;

    private readonly List<VendorItemConversion> _conversions = [];
    public IReadOnlyCollection<VendorItemConversion> Conversions => _conversions;

    public VendorItem(
        int vendorId,
        string sku,
        decimal packSize,
        int packUnitId,
        decimal mostRecentPrice = 0m,
        string? description = null,
        int? inventoryItemId = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vendorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packUnitId);

        if (mostRecentPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(mostRecentPrice));

        if (inventoryItemId is <= 0)
            throw new ArgumentOutOfRangeException(nameof(inventoryItemId));

        VendorId = vendorId;
        Sku = sku.Trim();
        PackSize = packSize;
        PackUnitId = packUnitId;
        MostRecentPrice = mostRecentPrice;
        Description = NormalizeOptional(description);
        InventoryItemId = inventoryItemId;
    }

    private VendorItem()
    {
        Sku = string.Empty;
    }

    public void UpdateDescription(string? description)
    {
        Description = NormalizeOptional(description);
    }

    public void UpdatePackaging(decimal packSize, int packUnitId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packUnitId);

        PackSize = packSize;
        PackUnitId = packUnitId;
    }

    public void UpdateMostRecentPrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        
        MostRecentPrice = price;
    }

    public void LinkInventoryItem(int inventoryItemId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inventoryItemId);
        InventoryItemId = inventoryItemId;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}