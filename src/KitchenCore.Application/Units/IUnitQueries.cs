using KitchenCore.Domain.Units;

namespace KitchenCore.Application.Units;

public interface IUnitQueries
{
    Task<IReadOnlyList<Unit>> GetAllAsync(CancellationToken cancellationToken = default);
}