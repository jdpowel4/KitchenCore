
namespace KitchenCore.Application.Initialization;

public interface IApplicationInitalizer
{
    Task<InitializationResult> InitializeAsync(CancellationToken cancellationToken = default);
}