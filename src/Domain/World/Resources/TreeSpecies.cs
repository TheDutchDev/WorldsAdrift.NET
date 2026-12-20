namespace WorldsAdrift.Domain.World.Resources;

/// <param name="Id">Also the name of the prefab.</param>
/// <param name="Wood">The item type of its wood.</param>
/// <param name="Sections">The number of pieces it can fall apart into.</param>
public sealed record TreeSpecies(string Id, string Wood, int Sections)
{
    /// <summary>One bit for every section.</summary>
    public int AllSections => (1 << Sections) - 1;
}
