using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record ShipPartRecord(
    string Type, Design? Design, IReadOnlyList<ItemRecord> Materials, IReadOnlyList<float> Corners, IReadOnlyList<ItemRecord> Contents, int Fuel)
{
    private const int CoordinatesPerCorner = 3;

    public static ShipPartRecord From(ShipPart part) => new(
        part.Type.Id,
        part.Design,
        ItemRecord.From(part.Materials),
        [.. part.Corners.SelectMany(corner => new[] { corner.X, corner.Y, corner.Z })],
        [.. part.Contents.Select(ItemRecord.From)],
        part.Fuel);

    public ShipPart ToPart(IItemCatalog items, IShipPartCatalog parts) => new(
        parts.Find(Type) ?? throw new InvalidDataException($"A saved ship has the unknown part '{Type}'."),
        Design,
        ItemRecord.ToStacks(Materials, items))
    {
        Corners = [.. Corners.Chunk(CoordinatesPerCorner).Select(corner => new Vector3(corner[0], corner[1], corner[2]))],
        Contents = [.. Contents.Select(item => item.ToItem(items))],
        Fuel = Fuel,
    };
}
