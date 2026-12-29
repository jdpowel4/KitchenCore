using KitchenCore.Domain.Items;
using KitchenCore.Domain.Units;

namespace KitchenCore.Domain.Recipes;

public sealed class Recipe
{
    public int ItemId { get; private set; }
    public string? Description { get; private set; }
    public int? CategoryId { get; private set; }
    public decimal YieldQuantity { get; private set; }
    public int YieldUnitId { get; private set; }
    public decimal ServingQuantity { get; private set; }
    public int ServingUnitId { get; private set; }
    public bool IsActive { get; private set; }
    public bool Locked { get; private set; }
    
    public Item Item { get; private set; } = null!;
    public RecipeCategory? Category { get; private set; }
    public Unit YieldUnit { get; private set; } = null!;
    public Unit ServingUnit { get; private set; } = null!;

    public Recipe(
        Item item,
        decimal yieldQuantity,
        int yieldUnitId,
        decimal servingQuantity,
        int servingUnitId,
        string? description,
        int? categoryId = null)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (yieldQuantity <= 0m)
            throw new ArgumentOutOfRangeException(nameof(yieldQuantity));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(yieldUnitId);
        if (servingQuantity <= 0m)
            throw new ArgumentOutOfRangeException(nameof(servingQuantity));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(servingUnitId);

        Item = item;
        ItemId = item.Id;
        Description = NormalizeOptional(description);
        CategoryId = categoryId;
        YieldQuantity = yieldQuantity;
        YieldUnitId = yieldUnitId;
        ServingQuantity = servingQuantity;
        ServingUnitId = servingUnitId;
        IsActive = true;
        Locked = false;
    }

    public Recipe()
    {
        Description = string.Empty;
    }

    private string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}