using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Domain.Items;

/// <summary>An amount of identical items.</summary>
public sealed record ItemStack(ItemType Type, int Amount, IReadOnlyDictionary<string, string> Properties, int Quality = 0)
{
    private const float BestQuality = 10;

    public ItemStack(ItemType type, int amount = 1) : this(type, amount, type.Properties)
    {
    }

    /// <summary>What it teaches, or null when it is no schematic.</summary>
    public Schematic? Schematic { get; init; }

    /// <summary>What it changes in a schematic, or null when it is no cipher.</summary>
    public Cipher? Cipher { get; init; }

    /// <summary>The id of the island to which it points. Only a compass of the Marauders has one, once it was used.</summary>
    public string? Treasure { get; init; }

    /// <summary>The piece of an old writing that it is, or null when it is something else.</summary>
    public LoreId? Lore { get; init; }

    /// <summary>What it does for a ship part. A good quality does more, but even the worst does more than half as much as the best.</summary>
    public float TraitOf(MaterialTrait trait) => Type.Traits.GetValueOrDefault(trait) * (BestQuality + Quality) / (2 * BestQuality);

    /// <summary>In kilograms.</summary>
    public float Weight => Type.Weight * Amount;

    public bool IsSameKindAs(ItemStack other) =>
        Type.Id == other.Type.Id
        && Quality == other.Quality
        && Schematic?.Id == other.Schematic?.Id
        && Cipher == other.Cipher
        && Treasure == other.Treasure
        && Lore == other.Lore
        && Properties.Count == other.Properties.Count
        && Properties.All(property => other.Properties.TryGetValue(property.Key, out string? value) && value == property.Value);
}
