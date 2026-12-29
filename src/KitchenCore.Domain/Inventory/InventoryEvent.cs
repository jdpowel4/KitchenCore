using System.Diagnostics.Contracts;
using KitchenCore.Domain.Common;
using KitchenCore.Domain.Purchases;
using KitchenCore.Domain.Recipes;

namespace KitchenCore.Domain.Inventory;

public sealed class InventoryEvent : AuditableEntity
{
    public InventoryEventType EventType { get; private set; }

    public int? PurchaseId { get; private set; }
    public int? RecipeId { get; private set; }

    public string? Notes { get; private set; }

    public Purchase? Purchase { get; private set; }
    public Recipe? Recipe { get; private set; }

    private readonly List<InventoryLot> _lots = [];
    public IReadOnlyCollection<InventoryLot> Lots => _lots;

    private readonly List<InventoryTransaction> _transactions = [];
    public IReadOnlyCollection<InventoryTransaction> Transactions => _transactions;

    public InventoryEvent(
        InventoryEventType eventType,
        int? purchaseId = null,
        int? recipeId = null,
        string? notes = null)
    {
        if (purchaseId.HasValue && purchaseId.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(purchaseId));
        if (recipeId.HasValue && recipeId.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(recipeId));
        
        EventType = eventType;
        PurchaseId = purchaseId;
        RecipeId = recipeId;
        Notes = NormalizedOptional(notes);
    }

    private InventoryEvent() { }

    private static string? NormalizedOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}