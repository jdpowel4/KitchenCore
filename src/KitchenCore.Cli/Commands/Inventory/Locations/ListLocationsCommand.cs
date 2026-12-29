using KitchenCore.Application.Inventory.Locations;

namespace KitchenCore.Cli.Commands.Inventory.Locations;

public sealed class ListLocationsCommand(ILocationQueries locationQueries)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var locations = await locationQueries.GetAllAsync(cancellationToken);

        if (locations.Count == 0)
        {
            Console.WriteLine("No Inventory Locations Found");
            return;
        }
        Console.WriteLine("KitchenCore - Inventory Locations");
        Console.WriteLine(new string('-', 35));
        Console.WriteLine();

        int sort = 1;
        foreach (var location in locations)
        {
            if (location.SortOrder == 0)
                Console.WriteLine($"{sort}.  {location.Name}");
            else
                Console.WriteLine($"{location.SortOrder}. {location.Name}");
            sort++;
        }
        Console.WriteLine();
        Console.WriteLine($"Total locations: {locations.Count}");
    }
}