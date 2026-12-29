using KitchenCore.Domain.Common;
using KitchenCore.Domain.Purchases;

namespace KitchenCore.Domain.Vendors;

public sealed class Vendor : Entity
{
    public string Name { get; private set; }
    public string? AccountNumber { get; private set; }
    public bool IsActive { get; private set; }
    public string? Notes { get; private set; }

    private readonly List<Purchase> _purchases = [];
    public IReadOnlyCollection<Purchase> Purchases => _purchases;

    private readonly List<VendorItem> _vendorItems = [];
    public IReadOnlyCollection<VendorItem> VendorItems => _vendorItems;

    private readonly List<VendorContact> _contacts = [];
    public IReadOnlyCollection<VendorContact> Contacts => _contacts;

    public Vendor(
        string name,
        string? accountNumber = null,
        string? notes = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        AccountNumber = NormalizeOptional(accountNumber);
        IsActive = true;
        Notes = NormalizeOptional(notes);
    }

    private Vendor()
    {
        Name = string.Empty;
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public void UpdateAccountNumber(string? accountNumber)
    {
        AccountNumber = NormalizeOptional(accountNumber);
    }

    public void UpdateNotes(string? notes)
    {
        Notes = NormalizeOptional(notes);
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static string? NormalizeOptional(string? value)
    {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}