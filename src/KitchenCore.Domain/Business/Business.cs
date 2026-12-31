using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Business;

public sealed class Business : Entity
{
    public string LegalName { get; private set; }
    public string DbaName { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }
    public string? Website { get; private set; }
    public string Address { get; private set; }
    public string? Address2 { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string ZipCode { get; private set; }
    public string Country { get; private set; }
    public string? LogoPath { get; private set; }
    public decimal? SalesTaxRate { get; private set; }

    public Business(
        string legalName,
        string dbaName,
        string phone,
        string email,
        string address,
        string city,
        string state,
        string zipCode,
        string country,
        string? website = null,
        string? address2 = null,
        string? logoPath = null,
        decimal? salesTaxRate = null
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(legalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(dbaName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        ArgumentException.ThrowIfNullOrWhiteSpace(zipCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        if (salesTaxRate is < 0m or > 1m)
            throw new ArgumentOutOfRangeException(nameof(salesTaxRate));
        

        LegalName = legalName.Trim();
        DbaName = dbaName.Trim();
        Phone = phone.Trim();
        Email = email.Trim();
        Website = NormalizeOptional(website);
            Address = address.Trim();Address2 = NormalizeOptional(address2);
        City = city.Trim();
        State = state.Trim();
        ZipCode = zipCode.Trim();
        Country = country.Trim();
        LogoPath = NormalizeOptional(logoPath);
        SalesTaxRate = salesTaxRate;
    }

    private Business()
    {
        LegalName = string.Empty;
        DbaName = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
        Address = string.Empty;
        City = string.Empty;
        State = string.Empty;
        ZipCode = string.Empty;
        Country = string.Empty;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}