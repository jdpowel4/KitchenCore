using KitchenCore.Domain.Common;

namespace KitchenCore.Domain.Recipes;

public sealed class RecipeTag : Entity
{
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<Recipe> _recipes = [];
    public IReadOnlyCollection<Recipe> Recipes => _recipes;

    public RecipeTag(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        IsActive = true;
    }

    private RecipeTag()
    {
        Name = string.Empty;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}