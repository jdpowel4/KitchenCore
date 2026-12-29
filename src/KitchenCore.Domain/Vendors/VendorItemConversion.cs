using KitchenCore.Domain.Common;
using KitchenCore.Domain.Units;

namespace KitchenCore.Domain.Vendors;

public sealed class VendorItemConversion : Entity
{
    public int VendorItemId { get; private set; }
    public int SourceUnitId { get; private set; }
    public int TargetUnitId { get; private set; }
    public decimal Multiplier { get; private set; }
    
    public VendorItem VendorItem { get; private set; } = null!;
    public Unit SourceUnit { get; private set; } = null!;
    public Unit TargetUnit { get; private set; } = null!;

    public VendorItemConversion(
        int vendorItemId,
        int sourceUnitId,
        int targetUnitId,
        decimal multiplier)
    {   
        if (sourceUnitId == targetUnitId)
            throw new ArgumentException("Source and targer units cannot be the same.");
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vendorItemId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sourceUnitId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(targetUnitId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(multiplier);

        VendorItemId = vendorItemId;
        SourceUnitId = sourceUnitId;
        TargetUnitId = targetUnitId;
        Multiplier = multiplier;
    }

    private VendorItemConversion() { }
}