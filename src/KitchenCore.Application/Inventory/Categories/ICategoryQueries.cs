using KitchenCore.Domain.Inventory;

namespace KitchenCore.Application.Inventory.Categories;

public interface ICategoryQueries
{
    Task<IReadOnlyList<InventoryCategory>> GetAllAsync(CancellationToken cancellationToken = default);
}