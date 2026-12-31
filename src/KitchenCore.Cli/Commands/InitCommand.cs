using KitchenCore.Application.Initialization;
using Microsoft.Extensions.Logging;

namespace KitchenCore.Cli.Commands;

public sealed class InitCommand(IApplicationInitializer initializer, ILogger<InitCommand> logger)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        Console.WriteLine("Initializing KitchenCore...");
        Console.WriteLine();
        try
        {
            var result = await initializer.InitializeAsync(cancellationToken);

            Console.WriteLine("Database migrations: Complete");
            Console.WriteLine();
            Console.WriteLine("Reference Data:");
            Console.WriteLine($"  Units added:                  {result.UnitsAdded}");
            Console.WriteLine($"  Inventory categories added:   {result.CategoriesAdded}");
            Console.WriteLine($"  Locations added:              {result.LocationsAdded}");
            Console.WriteLine();
            Console.WriteLine("KitchenCore initialized successfully.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "KitchenCore initialization failed.");
            Console.WriteLine("Initialization Failed. See the application log for details.");
            throw;
        }
    }
}