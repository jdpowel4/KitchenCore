
namespace KitchenCore.Application.Initialization;

public interface IApplicationInitializer
{
    Task<InitializationResult> InitializeAsync(CancellationToken cancellationToken = default);
}