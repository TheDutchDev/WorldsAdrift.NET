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
    IReadOnlyList<AttachmentRecord> Parts,
    int Damage = 0)
{
    public double HoursOfNeglect { get; init; }

    public static ShipRecord From(StoredShip ship) => new(
        ship.Frame.Name,
        ship.Frame.Hull.Data,
        ItemRecord.From(ship.Frame.Materials),
        ship.Position,
        RotationRecord.From(ship.Rotation),
        [.. ship.Parts.Select(AttachmentRecord.From)],
        ship.Frame.Damage)
    {
        HoursOfNeglect = ship.Neglect.TotalHours,
    };

    public StoredShip ToShip(ItemReader items, IShipPartCatalog parts) => new(
        new ShipFrame(Name, HullRecord.ToHull(Hull), items.ReadStacks(Materials)) { Damage = Damage },
        Position,
        Rotation.ToQuaternion(),
        [.. Parts.Select(part => part.ToAttachment(items, parts))])
    {
        Neglect = TimeSpan.FromHours(HoursOfNeglect),
    };
}
