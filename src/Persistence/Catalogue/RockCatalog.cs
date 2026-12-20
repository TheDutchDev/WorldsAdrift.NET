using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class RockCatalog : IRockCatalog
{
    private readonly Dictionary<string, RockShape> _rocks =
        CatalogueFile.Read<RockShape>("rocks.json").ToDictionary(rock => rock.Variant);

    public RockShape Get(string variant) => _rocks[variant];
}
