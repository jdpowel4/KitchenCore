using KitchenCore.Domain.Inventory;
using KitchenCore.Domain.Items;
using KitchenCore.Domain.Units;
using KitchenCore.Domain.Purchases;
using KitchenCore.Domain.Vendors;
using KitchenCore.Domain.Business;
using Microsoft.EntityFrameworkCore;
using KitchenCore.Domain.Common;
using KitchenCore.Domain.Recipes;


namespace KitchenCore.Infrastructure.Persistence;

public sealed class KitchenCoreDbContext : DbContext
{
    public KitchenCoreDbContext(DbContextOptions<KitchenCoreDbContext> options) : base(options) { }

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<InventoryCategory> InventoryCategories => Set<InventoryCategory>();
    public DbSet<InventoryLocation> InventoryLocations => Set<InventoryLocation>();
    public DbSet<InventoryEvent> InventoryEvents => Set<InventoryEvent>();
    public DbSet<InventoryLot> InventoryLots => Set<InventoryLot>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<VendorItem> VendorItems => Set<VendorItem>();
    public DbSet<VendorContact> VendorContact => Set<VendorContact>();
    public DbSet<VendorItemConversion> VendorItemConversions => Set<VendorItemConversion>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItem => Set<PurchaseItem>();
    public DbSet<Business> Business => Set<Business>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeCategory> RecipeCategories => Set<RecipeCategory>();
    public DbSet<RecipeComponent> RecipeComponents => Set<RecipeComponent>();
    public DbSet<RecipeTag> RecipeTags => Set<RecipeTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KitchenCoreDbContext).Assembly);
    }

    private void UpdateAuditTimestamps()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(x => x.CreatedAt).CurrentValue = now;
                entry.Property(x => x.UpdatedAt).CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.CreatedAt).IsModified = false;
                entry.Property(x => x.UpdatedAt).CurrentValue = now;
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}