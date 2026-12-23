using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class DesignCatalog : IDesignCatalog
{
    public IReadOnlyCollection<DesignRecipe> Recipes { get; } = CatalogueFile.Read<DesignRecipe>("designs.json");

    public IReadOnlyDictionary<string, IReadOnlyList<GradeName>> Grades { get; } =
        CatalogueFile.ReadOne<IReadOnlyDictionary<string, IReadOnlyList<GradeName>>>("grades.json");
}
