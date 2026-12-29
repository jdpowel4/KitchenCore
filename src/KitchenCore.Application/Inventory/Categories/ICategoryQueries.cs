using KitchenCore.Domain.Inventory;

namespace KitchenCore.Application.Inventory.Categories;

public interface ICategoreyQueries
{
    Task<IReadOnlyList<InventoryCategory>> GetAllAsync(CancellationToken cancellationToken = default);
}