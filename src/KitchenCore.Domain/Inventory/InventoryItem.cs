using KitchenCore.Domain.Common;
using KitchenCore.Domain.Items;
using KitchenCore.Domain.Units;

namespace KitchenCore.Domain.Inventory;

public sealed class InventoryItem
{
    public int ItemId { get; private set; }
    public int CategoryId { get; private set; }
    public int? LocationId { get; private set; }
    public int BaseUnitId { get; private set; }
    public decimal UsableFactor { get; private set; }

    // Navigation properties
    public Item Item { get; private set; } = null!;
    public InventoryCategory Category { get; private set; } = null!;
    public Unit BaseUnit { get; private set; } = null!;
    public InventoryLocation? Location { get; private set; }

    public InventoryItem(Item item, int categoryId, int baseUnitId, decimal usableFactor = 1.0m, int? locationId = null)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseUnitId);
        if (locationId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(locationId));
        }
        if (usableFactor <= 0 || usableFactor > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(usableFactor), "Usable Factor must be greater than zero and no greater than one.");
        }

        Item = item;
        ItemId = item.Id;
        CategoryId = categoryId;
        BaseUnitId = baseUnitId;
        LocationId = locationId;
        UsableFactor = usableFactor;
    }

    private InventoryItem() { }
}