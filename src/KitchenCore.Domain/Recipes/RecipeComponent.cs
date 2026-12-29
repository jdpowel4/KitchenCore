using KitchenCore.Domain.Common;
using KitchenCore.Domain.Items;
using KitchenCore.Domain.Units;

namespace KitchenCore.Domain.Recipes;

public sealed class RecipeComponent : Entity
{
    public int RecipeId { get; private set; }
    public int ItemId { get; private set; }
    public decimal Quantity { get; private set; }
    public int UnitId { get; private set; }
    public string? PreInstructions { get; private set; }
    public string? PostInstructions { get; private set; }
    public int? SortOrder { get; private set; }

    public Recipe Recipe { get; private set; } = null!;
    public Item Item { get; private set; } = null!;
    public Unit Unit { get; private set; } = null!;

    public RecipeComponent(
        int recipeId,
        int itemId,
        decimal quantity,
        int unitId,
        string? preInstructions,
        string? postInstructions,
        int? sortOrder = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(recipeId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);
        if (quantity < 0m)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitId);

        RecipeId = recipeId;
        ItemId = itemId;
        Quantity = quantity;
        UnitId = unitId;
        PreInstructions = NormalizeOptional(preInstructions);
        PostInstructions = NormalizeOptional(postInstructions);
        SortOrder = sortOrder;
    }

    private RecipeComponent() { }

    private string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}