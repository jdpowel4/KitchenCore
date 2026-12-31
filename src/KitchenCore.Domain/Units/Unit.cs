using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Units;

public sealed class Unit : Entity
{
    public string Name { get; private set; }
    public string Abbreviation { get; private set; }
    public UnitCategory Category { get; private set; }
    public decimal? Factor { get; private set; }

    public Unit(
        string name,
        string abbreviation,
        UnitCategory category,
        decimal? factor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(abbreviation);
        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category));
        if (factor is <= 0m)
            throw new ArgumentOutOfRangeException(nameof(factor), "A conversion factor must be greater than zero.");

        Name = name.Trim();
        Abbreviation = abbreviation.Trim();
        Category = category;
        Factor = factor;
    }

    private Unit()
    {
        Name = string.Empty;
        Abbreviation = string.Empty;
    }
}