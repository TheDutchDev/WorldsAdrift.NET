using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class TreeCatalog : ITreeCatalog
{
    private readonly Dictionary<string, TreeSpecies> _species =
        CatalogueFile.Read<TreeSpecies>("trees.json").ToDictionary(species => species.Id);

    public TreeSpecies Get(string id) => _species[id];
}
