using KitchenCore.Domain.Inventory;
using KitchenCore.Domain.Items;
using KitchenCore.Domain.Units;
using KitchenCore.Domain.Purchases;
using KitchenCore.Domain.Vendors;
using KitchenCore.Domain.Business;
using Microsoft.EntityFrameworkCore;


namespace KitchenCore.Infrastructure.Persistence;

public sealed class KitchenCoreDbContext : DbContext
{
    public KitchenCoreDbContext(DbContextOptions<KitchenCoreDbContext> options) : base(options) { }

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<InventoryCategory> InventoryCategories => Set<InventoryCategory>();
    public DbSet<InventoryLocation> InventoryLocations => Set<InventoryLocation>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<VendorItem> VendorItems => Set<VendorItem>();
    public DbSet<VendorContact> VendorContact => Set<VendorContact>();
    public DbSet<VendorItemConversion> VendorItemConversions => Set<VendorItemConversion>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItem => Set<PurchaseItem>();
    public DbSet<Business> Business => Set<Business>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KitchenCoreDbContext).Assembly);
    }
}