using KitchenCore.Application.Initialization;
using KitchenCore.Application.Units;
using KitchenCore.Application.Inventory.Categories;
using KitchenCore.Application.Inventory.Locations;
using KitchenCore.Infrastructure.Persistence;
using KitchenCore.Infrastructure.Persistence.Initialization;
using KitchenCore.Infrastructure.Units;
using KitchenCore.Infrastructure.Inventory.Categories;
using KitchenCore.Infrastructure.Inventory.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KitchenCore.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<KitchenCoreDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<ReferenceDataSeeder>();
        services.AddScoped<IApplicationInitalizer, EfApplicationInitializer>();
        services.AddScoped<IUnitQueries, EfUnitQueries>();
        services.AddScoped<ILocationQueries, EfLocationQueries>();
        services.AddScoped<ICategoreyQueries, EfCategoreyQueries>();
        services.AddScoped<ICategoryCommands, EfCategtoryCommands>();
        
        return services;
    }
}