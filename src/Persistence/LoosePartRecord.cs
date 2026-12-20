using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record LoosePartRecord(ShipPartRecord Part, WorldPosition Position, RotationRecord Rotation)
{
    public static LoosePartRecord From(StoredPart part) =>
        new(ShipPartRecord.From(part.Part), part.Position, RotationRecord.From(part.Rotation));

    public StoredPart ToPart(IItemCatalog items, IShipPartCatalog parts) =>
        new(Part.ToPart(items, parts), Position, Rotation.ToQuaternion());
}
