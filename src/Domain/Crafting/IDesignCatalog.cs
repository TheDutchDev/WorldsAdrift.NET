namespace WorldsAdrift.Domain.Crafting;

public interface IDesignCatalog
{
    IReadOnlyCollection<DesignRecipe> Recipes { get; }
}
