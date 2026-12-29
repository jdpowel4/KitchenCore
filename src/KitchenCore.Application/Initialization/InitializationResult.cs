namespace KitchenCore.Application.Initialization;

public sealed record InitializationResult(
    int UnitsAdded,
    int CategoriesAdded,
    int LocationsAdded);