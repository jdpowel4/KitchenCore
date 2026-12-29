using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using KitchenCore.Domain.Inventory;
using KitchenCore.Domain.Units;
using KitchenCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KitchenCore.Infrastructure.Persistence.Initialization;

public sealed class ReferenceDataSeeder(KitchenCoreDbContext dbContext)
{
    public async Task<ReferenceSeedDataResults> SeedAsync(CancellationToken cancellationToken = default)
    {
        int unitsAdded = await SeedUnitsAsync(cancellationToken);
        int categoriesAdded = await SeedCategoriesAsync(cancellationToken);
        int locationsAdded = await SeedLocationsAsync(cancellationToken);

        return new ReferenceSeedDataResults(unitsAdded, categoriesAdded, locationsAdded);
    }

    private async Task<int> SeedUnitsAsync(CancellationToken cancellationToken)
    {
        var unitsToSeed = new (string Name, string Abbreviation, UnitCategory Category, decimal? Factor)[]
        {
            ("Ounce", "oz", UnitCategory.Weight, 1m),
            ("Pound", "lb", UnitCategory.Weight, 16m),
            ("Gram", "g", UnitCategory.Weight, 0.0352739619495804m),
            ("Kilogram", "kg", UnitCategory.Weight, 35.2739619495804m),

            ("Fluid Ounce", "fl oz", UnitCategory.Volume, 1m),
            ("Cup", "cup", UnitCategory.Volume, 8m),
            ("Pint", "pt", UnitCategory.Volume, 16m),
            ("Quart", "qt", UnitCategory.Volume, 32m),
            ("Gallon", "gal", UnitCategory.Volume, 128m),
            ("Milliliter", "mL", UnitCategory.Volume, 0.033814022701843m),
            ("Liter", "L", UnitCategory.Volume, 33.814022701843m),

            ("Each", "ea", UnitCategory.Count, 1m),
            ("Dozen", "dz", UnitCategory.Count, 12m)
        };

        var existingUnits = await dbContext.Units.ToListAsync(cancellationToken);
        int added = 0;

        foreach (var unitData in unitsToSeed)
        {
            bool exists = existingUnits.Any(unit => string.Equals(unit.Abbreviation, unitData.Abbreviation, StringComparison.OrdinalIgnoreCase));

            if (exists)
                continue;
            
            var unit = new Unit(
                unitData.Name,
                unitData.Abbreviation,
                unitData.Category,
                unitData.Factor);

            dbContext.Units.Add(unit);
            existingUnits.Add(unit);
            added++;
        }

        if (added > 0)
            await dbContext.SaveChangesAsync(cancellationToken);
        return added;
    }

    private async Task<int> SeedCategoriesAsync(CancellationToken cancellationToken)
    {
        var categoriesToSeed = new (string Name, string? ParentName)[]
        {
            // Top-level categories.
            ("Meat", null),
            ("Dairy", null),
            ("Produce", null),
            ("Dry Goods", null),
            ("Frozen", null),
            ("Bakery", null),
            ("Beverages", null),
            ("Supplies", null),

            // Meat.
            ("Beef", "Meat"),
            ("Pork", "Meat"),
            ("Poultry", "Meat"),
            ("Seafood", "Meat"),

            // Dairy.
            ("Cheese", "Dairy"),
            ("Milk", "Dairy"),
            ("Butter", "Dairy"),
            ("Eggs", "Dairy"),

            // Produce.
            ("Fruits", "Produce"),
            ("Vegetables", "Produce"),

            // Dry Goods.
            ("Flour", "Dry Goods"),
            ("Sugar", "Dry Goods"),
            ("Spices", "Dry Goods"),
            ("Grains", "Dry Goods"),

            // Frozen.
            ("Frozen Foods", "Frozen"),

            // Bakery.
            ("Bread", "Bakery"),
            ("Rolls", "Bakery"),
            ("Desserts", "Bakery"),

            // Beverages.
            ("Soft Drinks", "Beverages"),
            ("Juices", "Beverages"),

            // Supplies.
            ("Paper Products", "Supplies"),
            ("Cleaning Supplies", "Supplies")
        };

        int added = 0;

        var existingCategories = await dbContext.InventoryCategories.ToListAsync(cancellationToken);
        
        foreach (var categoryData in categoriesToSeed.Where(category => category.ParentName is null))
        {
            bool exists = existingCategories.Any(category => category.ParentId is null && string.Equals(category.Name, categoryData.Name, StringComparison.OrdinalIgnoreCase));
            if (exists)
                continue;
            
            var category = new InventoryCategory(categoryData.Name);

            dbContext.InventoryCategories.Add(category);
            existingCategories.Add(category);
            added++;
        }

        if (added > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        existingCategories = await dbContext.InventoryCategories.ToListAsync(cancellationToken);

        foreach (var categoryData in categoriesToSeed.Where(category => category.ParentName is not null))
        {
            var parent = existingCategories.FirstOrDefault(category => category.ParentId is null && string.Equals(category.Name, categoryData.ParentName, StringComparison.OrdinalIgnoreCase));

            if (parent is null)
                continue;

            bool exists = existingCategories.Any(category =>
                category.ParentId == parent.Id &&
                string.Equals(
                    category.Name,
                    categoryData.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (exists)
                continue;
            
            var category = new InventoryCategory(
                categoryData.Name,
                parent.Id);

            dbContext.InventoryCategories.Add(category);
            existingCategories.Add(category);
            added++;
        }

        if (added > 0)
            await dbContext.SaveChangesAsync(cancellationToken);
        
        return added;
    }

    private async Task<int> SeedLocationsAsync(CancellationToken cancellationToken)
    {
        var locationsToSeed = new[]
        {
            "Walk-in Cooler",
            "Dry Stock",
            "Reach-in Cooler",
            "Reach-in Freezer",
            "Kitchen Line",
            "Wait Station"
        };

        var existingLocations = await dbContext.InventoryLocations.ToListAsync(cancellationToken);

        int added = 0;

        for (int i = 0; i < locationsToSeed.Length; i++)
        {
            string locationsName = locationsToSeed[i];

            bool exists = existingLocations.Any(location =>
                string.Equals(
                    location.Name,
                    locationsName,
                    StringComparison.OrdinalIgnoreCase));
            if (exists)
                continue;
            var location = new InventoryLocation(locationsName);
            dbContext.InventoryLocations.Add(location);
            existingLocations.Add(location);
            added++;
        }

        if (added > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        return added;
    }
}