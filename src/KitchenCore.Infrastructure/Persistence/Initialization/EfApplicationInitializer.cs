using KitchenCore.Application.Initialization;
using KitchenCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KitchenCore.Infrastructure.Persistence.Initialization;

public sealed class EfApplicationInitializer(KitchenCoreDbContext dbContext, ReferenceDataSeeder seeder) : IApplicationInitializer
{
    public async Task<InitializationResult> InitializeAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        var seedResult = await seeder.SeedAsync(cancellationToken);

        return new InitializationResult(
            seedResult.UnitsAdded,
            seedResult.CategoriesAdded,
            seedResult.LocationsAdded);
    }
}