namespace WorldsAdrift.Domain.Crafting;

/// <summary>A device that makes some of the qualities of a schematic better, at the cost of others.</summary>
/// <param name="Group">The group of schematics that it fits in.</param>
/// <param name="Rarity">That of the schematic it was made from.</param>
/// <param name="Changes">What is added to each quality.</param>
public sealed record Cipher(string Group, Rarity Rarity, IReadOnlyDictionary<string, int> Changes)
{
    /// <summary>The quality that it is made for.</summary>
    public string MainStat => Changes.MaxBy(change => change.Value).Key;
}
