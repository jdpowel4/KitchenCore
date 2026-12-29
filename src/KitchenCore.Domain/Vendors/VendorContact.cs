using System.ComponentModel;
using System.Diagnostics;
using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Vendors;

public sealed class VendorContact : Entity
{
    public int VendorId { get; private set; }
    public string Name { get; private set; }
    public string? JobTitle { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public bool IsPrimary { get; private set; }
    public bool IsActive{ get; private set; }

    public Vendor Vendor { get; private set; } = null!;

    public VendorContact(
        int vendorId,
        string name,
        string? jobTitle = null,
        string? phone = null,
        string? email = null,
        bool isPrimary = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vendorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        VendorId = vendorId;
        Name = name.Trim();
        JobTitle = NormalizeOptional(jobTitle);
        Phone = NormalizeOptional(phone);
        Email = NormalizeOptional(email);

        IsPrimary = isPrimary;
        IsActive = true;
    }

    private VendorContact()
    {
        Name = string.Empty;
    }

    public void UpdateDetails(
        string name,
        string? jobTitle,
        string? phone,
        string? email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        JobTitle = NormalizeOptional(jobTitle);
        Phone = NormalizeOptional(phone);
        Email = NormalizeOptional(email);
    }

    public void SetPrimary(bool isPrimary)
    {
        IsPrimary = isPrimary;
    }

    public void Activate() => IsActive = true;

    public void Deactivate()
    {
        IsActive = false;
        IsPrimary = false;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}