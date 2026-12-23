using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record ShipPartRecord(
    string Type, Design? Design, IReadOnlyList<ItemRecord> Materials, IReadOnlyList<float> Corners, IReadOnlyList<ItemRecord> Contents, int Fuel, int Damage = 0)
{
    private const int CoordinatesPerCorner = 3;

    /// <summary>The character and the name of who is registered at a personal reviver.</summary>
    public string? OwnerUid { get; init; }

    public string? OwnerName { get; init; }

    public float Charge { get; init; } = 1;

    public static ShipPartRecord From(ShipPart part) => new(
        part.Type.Id,
        part.Design,
        ItemRecord.From(part.Materials),
        [.. part.Corners.SelectMany(corner => new[] { corner.X, corner.Y, corner.Z })],
        [.. part.Contents.Select(ItemRecord.From)],
        part.Fuel,
        part.Damage)
    {
        OwnerUid = part.Owner?.Character.Value,
        OwnerName = part.Owner?.Name,
        Charge = part.Charge,
    };

    public ShipPart ToPart(ItemReader items, IShipPartCatalog parts) => new(
        parts.Find(Type) ?? throw new InvalidDataException($"A saved ship has the unknown part '{Type}'."),
        Design,
        items.ReadStacks(Materials))
    {
        Corners = [.. Corners.Chunk(CoordinatesPerCorner).Select(corner => new Vector3(corner[0], corner[1], corner[2]))],
        Contents = items.Read(Contents),
        Fuel = Fuel,
        Damage = Damage,
        Owner = OwnerUid is { } uid ? new Registration(new CharacterUid(uid), OwnerName ?? string.Empty) : null,
        Charge = Charge,
    };
}
