using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record FleetRecord(IReadOnlyList<ShipRecord> Ships, IReadOnlyList<LoosePartRecord> LooseParts)
{
    public static FleetRecord From(StoredShips ships) =>
        new([.. ships.Ships.Select(ShipRecord.From)], [.. ships.LooseParts.Select(LoosePartRecord.From)]);

    public StoredShips ToShips(IItemCatalog items, IShipPartCatalog parts) =>
        new([.. Ships.Select(ship => ship.ToShip(items, parts))], [.. LooseParts.Select(part => part.ToPart(items, parts))]);
}
