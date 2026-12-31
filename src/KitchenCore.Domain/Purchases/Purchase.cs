using KitchenCore.Domain.Common;
using KitchenCore.Domain.Vendors;

namespace KitchenCore.Domain.Purchases;

public sealed class Purchase : AuditableEntity
{
    public int VendorId { get; private set; }
    public string InvoiceNumber { get; private set; }
    public DateOnly InvoiceDate { get; private set; }
    public decimal? SalesTax { get; private set; }
    public decimal? FuelCharge { get; private set; }
    public int? ItemCount { get; private set; }
    public decimal InvoiceTotal { get; private set; }

    public Vendor Vendor { get; private set; } = null!;
    
    private readonly List<PurchaseItem> _items = [];
    public IReadOnlyCollection<PurchaseItem> Items => _items;

    public Purchase(
        int vendorId,
        string invoiceNumber,
        DateOnly invoiceDate,
        decimal invoiceTotal,
        decimal? salesTax = null,
        decimal? fuelCharge = null,
        int? itemCount = null
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vendorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(invoiceNumber);

        if (salesTax is < 0m)
            throw new ArgumentOutOfRangeException(nameof(salesTax));
        if (fuelCharge is < 0m)
            throw new ArgumentOutOfRangeException(nameof(fuelCharge));
        if (invoiceTotal is < 0m)
            throw new ArgumentOutOfRangeException(nameof(invoiceTotal));

        VendorId = vendorId;
        InvoiceNumber = invoiceNumber;
        InvoiceDate = invoiceDate;
        SalesTax = salesTax;
        FuelCharge = fuelCharge;
        InvoiceTotal = invoiceTotal;
        ItemCount = itemCount;
    }

    private Purchase()
    {
        InvoiceNumber = string.Empty;
    }

    public void UpdatePurchaseData(
        int vendorId,
        string invoiceNumber,
        DateOnly invoiceDate,
        decimal invoiceTotal,
        decimal? salesTax = null,
        decimal? fuelCharge = null,
        int? itemCount = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vendorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(invoiceNumber);

        VendorId = vendorId;
        InvoiceNumber = invoiceNumber.Trim();
        InvoiceDate = invoiceDate;
        SalesTax = salesTax;
        FuelCharge = fuelCharge;
        ItemCount = itemCount;
        InvoiceTotal = invoiceTotal;
    }
}