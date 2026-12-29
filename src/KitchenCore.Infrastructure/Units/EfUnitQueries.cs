using KitchenCore.Application.Units;
using KitchenCore.Domain.Units;
using KitchenCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KitchenCore.Infrastructure.Units;

public sealed class EfUnitQueries(KitchenCoreDbContext dbContext) : IUnitQueries
{
    public async Task<IReadOnlyList<Unit>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Units
            .AsNoTracking()
            .OrderBy(unit => unit.Category)
            .ThenBy(unit => unit.Factor)
            .ToListAsync(cancellationToken);
    }
}