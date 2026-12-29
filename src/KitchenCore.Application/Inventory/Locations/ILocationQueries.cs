using KitchenCore.Domain.Inventory;

namespace KitchenCore.Application.Inventory.Locations;

public interface ILocationQueries
{
    Task<IReadOnlyList<InventoryLocation>> GetAllAsync(CancellationToken cancellationToken = default);
}