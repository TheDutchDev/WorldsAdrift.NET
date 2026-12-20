using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence;

internal sealed record ItemRecord(
    int Id, string Type, int Amount, int Quality, IReadOnlyDictionary<string, string> Properties, GridPosition? Position, int? HotBarSlot)
{
    public static ItemRecord From(Item item) => new(
        item.Id, item.Stack.Type.Id, item.Stack.Amount, item.Stack.Quality, item.Stack.Properties, item.Position, item.HotBarSlot);

    public Item ToItem(IItemCatalog catalog)
    {
        ItemType type = catalog.Find(Type) ?? throw new InvalidDataException($"A saved inventory has the unknown item type '{Type}'.");
        return new Item(Id, new ItemStack(type, Amount, Properties, Quality), Position, HotBarSlot);
    }
}
