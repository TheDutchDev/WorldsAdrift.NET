using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeSchematicCatalog(IShipPartCatalog parts) : ISchematicCatalog
{
    public IReadOnlyCollection<Schematic> Schematics { get; init; } =
    [
        new Schematic(
            "helm", "Helm", "helms", TimeSpan.FromSeconds(10), new ShipPartProduct(parts.Find("helm")!), [new Requirement("Casing", "Wood/Metal", 30, "iron")])
        {
            Place = CraftingPlace.AssemblyStation,
        },
    ];

    public Schematic? Find(string id) => Schematics.SingleOrDefault(schematic => schematic.Id == id);
}
