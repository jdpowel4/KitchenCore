using KitchenCore.Cli.Commands;
using KitchenCore.Cli.Commands.Units;
using KitchenCore.Cli.Commands.Inventory.Locations;
using KitchenCore.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using KitchenCore.Cli.Commands.Inventory.Categories;

string instanceDirectory = Path.Combine(Directory.GetCurrentDirectory(), "instance");
Directory.CreateDirectory(instanceDirectory);
string logDirectory = Path.Combine(instanceDirectory, "Logs");
Directory.CreateDirectory(logDirectory);
string databasePath = Path.Combine(instanceDirectory, "kitchencore.db");

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.File(
        Path.Combine(logDirectory, "kitchencore-.log"),
        rollingInterval: RollingInterval.Infinite,
        rollOnFileSizeLimit: true,
        retainedFileCountLimit: 5,
        shared: true)
    .CreateLogger();

string connectionString = $"Data Source={databasePath}";

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();
builder.Services.AddSerilog();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<InitCommand>();
builder.Services.AddScoped<ListUnitsCommand>();
builder.Services.AddScoped<ListLocationsCommand>();
builder.Services.AddScoped<ListCategoriesCommand>();
builder.Services.AddScoped<CreateCategoryCommand>();

var host = builder.Build();

string? area = args.ElementAtOrDefault(0)?.ToLowerInvariant();
string? command = args.ElementAtOrDefault(1)?.ToLowerInvariant();
string? subcommand = args.ElementAtOrDefault(2)?.ToLowerInvariant();

switch (area)
{
    case ("init"):
    {
        await using var scope = host.Services.CreateAsyncScope();
        var initCommand = scope.ServiceProvider.GetRequiredService<InitCommand>();
        await initCommand.ExecuteAsync();
        break;
    }
    case ("units"):
        switch (command)
        {
            case ("list"):
            {
                await using var scope = host.Services.CreateAsyncScope();
    
                var listUnitsCommand = scope.ServiceProvider.GetRequiredService<ListUnitsCommand>();
            
                await listUnitsCommand.ExecuteAsync();
                break;
            }
        }
        break;
    case ("inventory"):
        switch(command)
        {
            case ("categories"):
                switch(subcommand)
                {
                    case ("create"):
                    {
                        string? name = args.ElementAtOrDefault(3);
                        string? parent = args.ElementAtOrDefault(4);

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("Category name is required.");
                            break;        
                        }

                        if (parent is not null)
                        {
                                    
                        } 
                        break; 
                    }
                    case ("list"):
                    {
                        await using var scope = host.Services.CreateAsyncScope();
                        var listCategoriesCommand = scope.ServiceProvider.GetRequiredService<ListCategoriesCommand>();
                        await listCategoriesCommand.ExecuteAsync();
                        break;
                    }
                }
                break;
            case ("locations"):
                switch(subcommand)
                {
                    case ("list"):
                    {
                        await using var scope = host.Services.CreateAsyncScope();
                        var listLocationsCommand = scope.ServiceProvider.GetRequiredService<ListLocationsCommand>();
                        await listLocationsCommand.ExecuteAsync();
                        break;
                    }
                }
                break;
        }
        break;
    

    case ("help"):
    case ("--help"):
    case ("-h"):
    case (null):
        Console.WriteLine("KitchenCore CLI");
        Console.WriteLine();
        Console.WriteLine("Available commands:");
        Console.WriteLine(" init                        Initalize the database");
        Console.WriteLine(" units list                  Display all units");
        Console.WriteLine(" inventory locations list    Display all inventory locations");
        Console.WriteLine(" help                        Display available commands");
        break;
    default:
        Console.WriteLine($"Unknown command: {string.Join(' ', args)}");
        Console.WriteLine("Run 'help' to see available commands.");
        return 1;            
}
await Log.CloseAndFlushAsync();
return 0;