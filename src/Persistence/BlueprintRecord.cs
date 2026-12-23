using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record BlueprintRecord(string Name, ShipRecord Ship)
{
    public static BlueprintRecord From(ShipBlueprint blueprint) => new(blueprint.Name, ShipRecord.From(blueprint.Ship));

    public ShipBlueprint ToBlueprint(ItemReader items, IShipPartCatalog parts) => new(Name, Ship.ToShip(items, parts));
}
