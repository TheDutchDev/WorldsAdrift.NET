using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class SchematicCatalog(IItemCatalog items, IShipPartCatalog parts) : ISchematicCatalog
{
    private readonly Dictionary<string, Schematic> _schematics = CatalogueFile.Read<SchematicRecord>("schematics.json")
        .ToDictionary(record => record.Id, record => record.ToSchematic(items, parts));

    public IReadOnlyCollection<Schematic> Schematics => _schematics.Values;

    public Schematic? Find(string id) => _schematics.GetValueOrDefault(id);
}
