using System.Text.Json.Serialization;
using Quaternion = System.Numerics.Quaternion;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Persistence;

internal sealed record PlacedItemRecord(ItemRecord Item, WorldPosition Position, RotationRecord Rotation, IReadOnlyList<ItemRecord> Contents)
{
    /// <summary>Only a shipyard has members.</summary>
    public IReadOnlyList<string> Members { get; init; } = [];

    /// <summary>Only for a shipyard.</summary>
    public int Damage { get; init; }

    /// <summary>Only for a tower.</summary>
    public Claim? Claim { get; init; }

    public static PlacedItemRecord From(PlacedItem placed) => new(
        ItemRecord.From(new Item(Id: 0, placed.Item, Position: null)),
        placed.Position,
        RotationRecord.From(placed.Rotation),
        [.. placed.Contents.Select(ItemRecord.From)])
    {
        Members = [.. placed.Members.Select(member => member.Value)],
        Damage = placed.Damage,
        Claim = placed.Claim,
    };

    public PlacedItem ToPlacedItem(ItemReader reader) => new(
        reader.Read(Item).Stack, Position, Rotation.ToQuaternion(), reader.Read(Contents))
    {
        Members = [.. Members.Select(member => new CharacterUid(member))],
        Damage = Damage,
        Claim = Claim,
    };
}
