using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record AttachmentRecord(ShipPartRecord Part, int? Parent, LocalPlaceRecord OnParent, LocalPlaceRecord OnShip)
{
    public static AttachmentRecord From(StoredAttachment attachment) => new(
        ShipPartRecord.From(attachment.Part),
        attachment.Parent,
        LocalPlaceRecord.From(attachment.OnParent),
        LocalPlaceRecord.From(attachment.OnShip));

    public StoredAttachment ToAttachment(ItemReader items, IShipPartCatalog parts) =>
        new(Part.ToPart(items, parts), Parent, OnParent.ToPlace(), OnShip.ToPlace());
}
