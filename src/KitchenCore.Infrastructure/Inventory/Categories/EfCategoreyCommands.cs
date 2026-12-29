using KitchenCore.Application.Inventory.Categories;
using KitchenCore.Domain.Inventory;
using KitchenCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KitchenCore.Infrastructure.Inventory.Categories;

public sealed class EfCategtoryCommands(KitchenCoreDbContext dbContext) : ICategoryCommands
{
    public async Task<int> CreateAsync(
        string name,
        CancellationToken cancellationToken,
        int? parentId = null)
    {
        var category = new InventoryCategory(name, parentId);

        dbContext.InventoryCategories.Add(category);

        await dbContext.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
    
}