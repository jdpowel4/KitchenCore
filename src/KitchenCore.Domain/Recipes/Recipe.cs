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
    public bool IsLocked { get; private set; }
    
    public Item Item { get; private set; } = null!;
    public RecipeCategory? Category { get; private set; }
    public Unit YieldUnit { get; private set; } = null!;
    public Unit ServingUnit { get; private set; } = null!;

    private readonly List<RecipeComponent> _components = [];
    public IReadOnlyCollection<RecipeComponent> Components => _components;

    private readonly List<RecipeTag> _tags = [];
    public IReadOnlyCollection<RecipeTag> Tags => _tags;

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
        IsLocked = false;
    }

    public Recipe()
    {
        Description = string.Empty;
    }

    public void AddTag(RecipeTag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        if (_tags.Any(x => x.Id == tag.Id))
            return;
        _tags.Add(tag);
    }

    public void RemoveTag(RecipeTag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        _tags.Remove(tag);
    }
    private string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}