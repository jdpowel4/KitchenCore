using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Inventory;

public sealed class InventoryLocation : Entity
{
    public string Name { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }

    public InventoryLocation(string name, int sortOrder = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        SortOrder = sortOrder;
        IsActive = true;
    }

    private InventoryLocation()
    {
        Name = string.Empty;
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public void ChangeSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}