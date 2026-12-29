using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Items;

public sealed class Item : AuditableEntity
{
    public string Name { get; private set; }
    public string? Sku { get; private set; }
    public string? Description { get; private set; }
    public ItemType ItemType { get; private set; }
    public bool IsActive { get; private set; }
    
    public Item(string name, ItemType itemType, string? sku = null, string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);

        if (!Enum.IsDefined(itemType))
        {
            throw new ArgumentOutOfRangeException(nameof(itemType));
        }

        Name = name.Trim();
        ItemType = itemType;
        Sku = NormalizeOptionalText(sku);
        Description = NormalizeOptionalText(description);
        IsActive = true;
    }

    private Item()
    {
        Name = string.Empty;
    }
    public void Deactivate()
    {
        IsActive = false;
    }
    public void Activate()
    {
        IsActive = true;
    }

    public void UpdateDescription(string? description)
    {
        Description = NormalizeOptionalText(description);
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}