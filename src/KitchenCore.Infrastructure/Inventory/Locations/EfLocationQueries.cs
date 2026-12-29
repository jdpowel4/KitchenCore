using KitchenCore.Application.Inventory.Locations;
using KitchenCore.Domain.Inventory;
using KitchenCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KitchenCore.Infrastructure.Inventory.Locations;

public sealed class EfLocationQueries(KitchenCoreDbContext dbContext) : ILocationQueries
{
    public async Task<IReadOnlyList<InventoryLocation>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.InventoryLocations
            .AsNoTracking()
            .OrderBy(location => location.SortOrder)
            .ThenBy(location => location.Name)
            .ToListAsync(cancellationToken);
    }
}