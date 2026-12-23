using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Persistence;

internal sealed record BagRecord(string Owner, WorldPosition Position, IReadOnlyList<ItemRecord> Contents)
{
    public static BagRecord From(StoredBag bag) => new(bag.Owner.Value, bag.Position, [.. bag.Contents.Select(ItemRecord.From)]);

    public StoredBag ToBag(ItemReader items) => new(new CharacterUid(Owner), Position, items.Read(Contents));
}
