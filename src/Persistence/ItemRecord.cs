using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence;

internal sealed record ItemRecord(
    int Id, string Type, int Amount, int Quality, IReadOnlyDictionary<string, string> Properties, GridPosition? Position, int? HotBarSlot)
{
    public static ItemRecord From(Item item) => new(
        item.Id, item.Stack.Type.Id, item.Stack.Amount, item.Stack.Quality, item.Stack.Properties, item.Position, item.HotBarSlot);

    public static IReadOnlyList<ItemRecord> From(IEnumerable<ItemStack> stacks) =>
        [.. stacks.Select(stack => From(new Item(Id: 0, stack, Position: null)))];

    public static IReadOnlyList<ItemStack> ToStacks(IEnumerable<ItemRecord> records, IItemCatalog catalog) =>
        [.. records.Select(record => record.ToItem(catalog).Stack)];

    public Item ToItem(IItemCatalog catalog)
    {
        ItemType type = catalog.Find(Type) ?? throw new InvalidDataException($"A saved inventory has the unknown item type '{Type}'.");
        return new Item(Id, new ItemStack(type, Amount, Properties, Quality), Position, HotBarSlot);
    }
}
