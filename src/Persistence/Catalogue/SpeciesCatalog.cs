using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class SpeciesCatalog : ISpeciesCatalog
{
    public IReadOnlyList<Species> All { get; } = CatalogueFile.Read<Species>("species.json");
}
