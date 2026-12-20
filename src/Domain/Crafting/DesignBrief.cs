namespace WorldsAdrift.Domain.Crafting;

/// <summary>Asks for a new design.</summary>
/// <param name="Part">The id of the ship part.</param>
/// <param name="Rarity">How good it has to be.</param>
public sealed record DesignBrief(string Part, Rarity Rarity);
