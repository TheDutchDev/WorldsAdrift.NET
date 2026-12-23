using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.Items;

/// <summary>One of the schematics that can be found in a chest: either one that exists, or a new design.</summary>
/// <param name="Tier">The regions where it is found most.</param>
/// <param name="Weight">How often it is found, compared to the others of its tier.</param>
public sealed record SchematicLoot(int Tier, int Weight)
{
    public string? Schematic { get; init; }

    public DesignBrief? Design { get; init; }
}
