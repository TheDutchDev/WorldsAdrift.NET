using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence;

/// <summary>Turns saved items into items again.</summary>
public sealed class ItemReader(IItemCatalog items, ISchematicCatalog schematics, IShipPartCatalog parts)
{
    internal Item Read(ItemRecord record)
    {
        ItemType type = items.Find(record.Type)
            ?? throw new InvalidDataException($"A saved inventory has the unknown item type '{record.Type}'.");
        ItemStack stack = new(type, record.Amount, record.Properties, record.Quality)
        {
            Schematic = record.Design?.ToSchematic(parts) ?? (record.Schematic is { } id ? schematics.Find(id) : null),
            Cipher = record.Cipher,
            Treasure = record.Treasure,
            Lore = record.Lore,
        };
        return new Item(record.Id, stack, record.Position, record.HotBarSlot);
    }

    internal IReadOnlyList<Item> Read(IEnumerable<ItemRecord> records) => [.. records.Select(Read)];

    internal IReadOnlyList<ItemStack> ReadStacks(IEnumerable<ItemRecord> records) => [.. records.Select(record => Read(record).Stack)];
}
