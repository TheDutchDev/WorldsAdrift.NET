namespace WorldsAdrift.Domain.Crafting;

/// <summary>What the designs of one ship part and rarity have in common.</summary>
/// <param name="Part">The id of the ship part.</param>
/// <param name="Group">The heading in the client's list of schematics.</param>
/// <param name="Points">What its qualities add up to, before they are rounded down.</param>
/// <param name="Modules">The shapes that each module can have.</param>
/// <param name="FirstNames">What the name can begin with.</param>
/// <param name="NamePattern">How the name is put together, from first names, grades and words.</param>
public sealed record DesignRecipe(
    string Part,
    Rarity Rarity,
    string Group,
    int SecondsToCraft,
    int Points,
    IReadOnlyList<string> Stats,
    IReadOnlyList<DesignRequirement> Requirements,
    IReadOnlyDictionary<string, IReadOnlyList<string>> Modules,
    IReadOnlyList<CasingName> FirstNames,
    string NamePattern)
{
    /// <summary>The parts of the name that tell nothing about the design.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Words { get; init; } = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>What an engine has instead when it is so strong that it is a jet.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> JetModules { get; init; } = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>The only designs that there are. Empty when every design is a new one.</summary>
    public IReadOnlyList<DesignModel> Models { get; init; } = [];
}
