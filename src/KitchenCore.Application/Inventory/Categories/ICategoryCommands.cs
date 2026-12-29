using KitchenCore.Domain.Inventory;

namespace KitchenCore.Application.Inventory.Categories;

public interface ICategoryCommands
{
    Task<int> CreateAsync(
        string name,
        CancellationToken cancellationToken = default,
        int? parentId = null);
    
    //Task<InventoryCategory?> GetByName(
    //    string name,
    //    CancellationToken cancellationToken = default); 
}