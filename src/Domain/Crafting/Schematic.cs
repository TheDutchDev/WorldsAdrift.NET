namespace WorldsAdrift.Domain.Crafting;

/// <param name="Group">The heading in the client's list of schematics.</param>
public sealed record Schematic(
    string Id, string Title, string Group, TimeSpan TimeToCraft, Product Product, IReadOnlyList<Requirement> Requirements)
{
    public CraftingPlace Place { get; init; }

    /// <summary>Everyone knows a common schematic from the start.</summary>
    public bool IsCommon { get; init; }

    /// <summary>What makes it different from other schematics of the same part, or null when there is only one.</summary>
    public Design? Design { get; init; }
}
