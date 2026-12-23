using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Persistence;

internal sealed record ItemRecord(
    int Id, string Type, int Amount, int Quality, IReadOnlyDictionary<string, string> Properties, GridPosition? Position, int? HotBarSlot)
{
    /// <summary>The id of the schematic that it teaches, when that is one that exists for everyone.</summary>
    public string? Schematic { get; init; }

    /// <summary>The schematic that it teaches, when there is only one of it.</summary>
    public DesignRecord? Design { get; init; }

    public Cipher? Cipher { get; init; }

    /// <summary>The id of the island to which a compass points.</summary>
    public string? Treasure { get; init; }

    public LoreId? Lore { get; init; }

    public static ItemRecord From(Item item) => new(
        item.Id, item.Stack.Type.Id, item.Stack.Amount, item.Stack.Quality, item.Stack.Properties, item.Position, item.HotBarSlot)
    {
        Schematic = item.Stack.Schematic is { Invention: null } schematic ? schematic.Id : null,
        Design = item.Stack.Schematic is { Invention: not null } design ? DesignRecord.From(design) : null,
        Cipher = item.Stack.Cipher,
        Treasure = item.Stack.Treasure,
        Lore = item.Stack.Lore,
    };

    public static IReadOnlyList<ItemRecord> From(IEnumerable<ItemStack> stacks) =>
        [.. stacks.Select(stack => From(new Item(Id: 0, stack, Position: null)))];
}
