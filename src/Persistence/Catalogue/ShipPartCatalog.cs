using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class ShipPartCatalog : IShipPartCatalog
{
    private readonly Dictionary<string, ShipPartType> _parts =
        CatalogueFile.Read<ShipPartType>("ship-parts.json").ToDictionary(part => part.Id);

    public IReadOnlyCollection<ShipPartType> Parts => _parts.Values;

    public ShipPartType? Find(string id) => _parts.GetValueOrDefault(id);
}
