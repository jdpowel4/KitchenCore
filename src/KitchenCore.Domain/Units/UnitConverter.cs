namespace KitchenCore.Domain.Units;

public sealed class UnitConverter
{
    public decimal Convert(decimal quantity, Unit source, Unit target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);

        if (ReferenceEquals(source, target) || (source.Id != 0 && source.Id == target.Id))
        {
            return quantity;
        }

        if (source.Category != target.Category)
        {
            throw new InvalidOperationException("Units must belong to the same category.");
        }

        if (source.Factor is null || target.Factor is null)
        {
            throw new InvalidOperationException("One or both units do not have a global conversion value.");
        }

        return quantity * source.Factor.Value / target.Factor.Value;
    }
}