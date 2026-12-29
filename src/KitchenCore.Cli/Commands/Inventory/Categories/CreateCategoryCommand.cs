using KitchenCore.Application.Inventory.Categories;

namespace KitchenCore.Cli.Commands.Inventory.Categories;

public sealed class CreateCategoryCommand(ICategoryCommands categoryCommands)
{
    public async Task ExecuteAsync(
        string name,
        CancellationToken cancellationToken = default,
        int? parentId = null)
    {
        int categoryId = await categoryCommands.CreateAsync(
            name,
            cancellationToken,
            parentId);
        
        Console.WriteLine("Catergory created successfully.");
        Console.WriteLine();
        Console.WriteLine($"Id: {categoryId}");
        Console.WriteLine($"Name: {name}");
    }
}