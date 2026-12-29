using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Inventory;

public sealed class InventoryCategory : Entity
{
    public string Name { get; private set; }
    public int? ParentId { get; private set; }
    public bool IsActive { get; private set; }
    public InventoryCategory? Parent { get; private set; }
    
    private readonly List<InventoryCategory> _children = [];
    public IReadOnlyCollection<InventoryCategory> Children => _children;

    public InventoryCategory(string name, int? parentId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        ParentId = parentId;
        IsActive = true;
    }

    private InventoryCategory()
    {
        Name = string.Empty;
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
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