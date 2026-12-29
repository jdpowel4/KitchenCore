using KitchenCore.Application.Inventory.Categories;
using KitchenCore.Domain.Inventory;
using KitchenCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KitchenCore.Infrastructure.Inventory.Categories;

public sealed class EfCategoreyQueries(KitchenCoreDbContext dbContext) : ICategoreyQueries
{
    public async Task<IReadOnlyList<InventoryCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.InventoryCategories
        .AsNoTracking()
        .OrderBy(category => category.ParentId == null
            ? category.Name
            : category.Parent!.Name)
        .ThenBy(category => category.ParentId.HasValue)
        .ThenBy(category => category.Name)
        .ToListAsync(cancellationToken);
    }
}
