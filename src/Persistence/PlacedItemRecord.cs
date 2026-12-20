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

    public static PlacedItemRecord From(PlacedItem placed) => new(
        ItemRecord.From(new Item(Id: 0, placed.Item, Position: null)),
        placed.Position,
        RotationRecord.From(placed.Rotation),
        [.. placed.Contents.Select(ItemRecord.From)])
    {
        Members = [.. placed.Members.Select(member => member.Value)],
    };

    public PlacedItem ToPlacedItem(IItemCatalog catalog) => new(
        Item.ToItem(catalog).Stack, Position, Rotation.ToQuaternion(), [.. Contents.Select(item => item.ToItem(catalog))])
    {
        Members = [.. Members.Select(member => new CharacterUid(member))],
    };
}
