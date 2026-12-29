using KitchenCore.Application.Units;

namespace KitchenCore.Cli.Commands.Units;

public sealed class ListUnitsCommand(IUnitQueries unitQueries)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var units = await unitQueries.GetAllAsync(cancellationToken);

        if (units.Count == 0)
        {
            Console.WriteLine("No Units found.");
            return;
        }
        Console.WriteLine("KitchenCore - Units");
        Console.WriteLine();
        Console.WriteLine(
            "{0,-20} {1,-12} {2,-12} {3,15}",
            "Name",
            "Abbreviation",
            "Category",
            "Factor");
        Console.WriteLine(new string('-', 63));

        foreach (var unit in units)
        {
            string factor = unit.Factor?.ToString("0.##########") ?? "-";

            Console.WriteLine(
                "{0,-20} {1,-12} {2,-12} {3,15}",
                unit.Name,
                unit.Abbreviation,
                unit.Category,
                factor);
        }

        Console.WriteLine();
        Console.WriteLine($"Total units: {units.Count}");
    }
}