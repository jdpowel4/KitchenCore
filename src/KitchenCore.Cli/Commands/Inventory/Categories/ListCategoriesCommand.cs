using KitchenCore.Application.Inventory.Categories;

namespace KitchenCore.Cli.Commands.Inventory.Categories;

public sealed class ListCategoriesCommand(ICategoreyQueries categoreyQueries)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var categories = await categoreyQueries.GetAllAsync(cancellationToken);

        if (categories.Count == 0)
        {
            Console.WriteLine("No Inventory Categories Found");
            return;
        }
        Console.WriteLine("KitchenCore - Inventory Categories");
        Console.WriteLine(new string('-', 35));
        Console.WriteLine();

        foreach (var category in categories)
        {
            string indent = category.ParentId is null ? "" : " ";
            Console.WriteLine($"{indent}{category.Name}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total categories: {categories.Count}");
    }
}