using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class ShipPartCatalog : IShipPartCatalog
{
    private readonly Dictionary<string, ShipPartType> _parts = Read().ToDictionary(part => part.Id);

    public IReadOnlyCollection<ShipPartType> Parts => _parts.Values;

    public ShipPartType? Find(string id) => _parts.GetValueOrDefault(id);

    private static IEnumerable<ShipPartType> Read()
    {
        Dictionary<string, ModuleKit> kits = CatalogueFile.Read<ModuleKit>("modules.json").ToDictionary(kit => kit.Part);
        return CatalogueFile.Read<ShipPartType>("ship-parts.json").Select(part => part with { Kit = kits.GetValueOrDefault(part.Id) });
    }
}
