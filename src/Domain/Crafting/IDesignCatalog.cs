namespace WorldsAdrift.Domain.Crafting;

public interface IDesignCatalog
{
    IReadOnlyCollection<DesignRecipe> Recipes { get; }

    /// <summary>The parts of names that designs earn with their qualities, from bad to good, by what a name pattern calls them.</summary>
    IReadOnlyDictionary<string, IReadOnlyList<GradeName>> Grades { get; }
}
