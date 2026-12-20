using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Persistence;

internal sealed record ShipRecord(
    string Name,
    byte[] Hull,
    IReadOnlyList<ItemRecord> Materials,
    WorldPosition Position,
    RotationRecord Rotation,
    IReadOnlyList<AttachmentRecord> Parts)
{
    public static ShipRecord From(StoredShip ship) => new(
        ship.Frame.Name,
        ship.Frame.Hull.Data,
        ItemRecord.From(ship.Frame.Materials),
        ship.Position,
        RotationRecord.From(ship.Rotation),
        [.. ship.Parts.Select(AttachmentRecord.From)]);

    public StoredShip ToShip(IItemCatalog items, IShipPartCatalog parts) => new(
        new ShipFrame(Name, HullRecord.ToHull(Hull), ItemRecord.ToStacks(Materials, items)),
        Position,
        Rotation.ToQuaternion(),
        [.. Parts.Select(part => part.ToAttachment(items, parts))]);
}
