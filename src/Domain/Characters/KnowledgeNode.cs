using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.Characters;

/// <summary>Something in the knowledge tree that can be bought with knowledge.</summary>
/// <param name="UsesToUnlock">How often it has to be bought before the nodes behind it can be bought.</param>
/// <param name="Parents">The nodes that have to be unlocked first.</param>
public sealed record KnowledgeNode(string Id, int Cost, int UsesToUnlock, IReadOnlyList<string> Parents)
{
    /// <summary>The ids of the schematics that it teaches.</summary>
    public IReadOnlyList<string> Teaches { get; init; } = [];

    /// <summary>The kind of schematic that is invented every time it is bought.</summary>
    public DesignBrief? Designs { get; init; }

    /// <summary>How many more schematics of each kind a character can remember.</summary>
    public int AddsSlots { get; init; }

    /// <summary>The group of schematics in which another cipher fits.</summary>
    public string? AddsCipherSlotTo { get; init; }

    public int CostGrowth { get; init; }

    public int HighestCost { get; init; } = int.MaxValue;

    public int MaximumUses { get; init; } = 1;

    public int CostAfter(int uses) => Math.Min(HighestCost, Cost + (uses * CostGrowth));

    /// <summary>There is always another design.</summary>
    public bool IsExhaustedAfter(int uses) => Designs is null && uses >= MaximumUses;
}
