namespace WorldsAdrift.Domain.Crafting;

/// <summary>What the designs of one ship part and rarity have in common.</summary>
/// <param name="Part">The id of the ship part.</param>
/// <param name="Group">The heading in the client's list of schematics.</param>
/// <param name="Modules">The shapes that each module can have.</param>
public sealed record DesignRecipe(
    string Part,
    Rarity Rarity,
    string Group,
    int SecondsToCraft,
    IReadOnlyList<string> Stats,
    IReadOnlyList<Requirement> Requirements,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Modules,
    IReadOnlyList<string> FirstNames,
    IReadOnlyList<string> LastNames);
