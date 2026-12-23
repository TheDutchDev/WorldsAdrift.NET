using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.Items;

/// <summary>One of the things that can be found in a chest.</summary>
/// <param name="Item">An item type id, or a category of which any item will do.</param>
/// <param name="Minimum">The smallest amount.</param>
/// <param name="Maximum">The largest amount.</param>
/// <param name="Weight">How often it is found, compared to the others.</param>
public sealed record LootEntry(string Item, int Minimum, int Maximum, int Weight)
{
    /// <summary>The first tier where it is found.</summary>
    public int LowestTier { get; init; }

    /// <summary>The last tier where it is found.</summary>
    public int HighestTier { get; init; } = int.MaxValue;

    /// <summary>The people on whose islands it is found, or null when that does not matter.</summary>
    public Culture? Culture { get; init; }

    /// <summary>How good it is, or null when that depends on the island.</summary>
    public int? Quality { get; init; }

    /// <summary>The id of the schematic, or null when it can be any schematic.</summary>
    public string? Schematic { get; init; }

    /// <summary>What a new schematic is for, or null when it can be any schematic.</summary>
    public DesignBrief? Design { get; init; }

    public bool IsFoundOn(Island island) =>
        LowestTier <= island.Tier && island.Tier <= HighestTier && (Culture is null || Culture == island.Culture);
}
