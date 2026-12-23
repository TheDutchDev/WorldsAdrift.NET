namespace WorldsAdrift.Domain.Crafting;

/// <summary>A slot of a new schematic.</summary>
/// <param name="Component">What the material becomes, such as "Casing".</param>
/// <param name="Material">An item type id, or a category of items, or several categories ("Wood/Metal").</param>
public sealed record DesignRequirement(string Component, string Material, string Icon)
{
    private const int AmountPerPoint = 2;

    /// <summary>How much it takes, when that is always the same.</summary>
    public int Amount { get; init; }

    /// <summary>Otherwise, the qualities that decide how much it takes. Players of the original game found out which.</summary>
    public IReadOnlyList<string> Stats { get; init; } = [];

    public Requirement For(IReadOnlyDictionary<string, float> stats) => new(
        Component, Material, Stats.Count == 0 ? Amount : (int)MathF.Round(AmountPerPoint * Stats.Sum(stat => stats[stat])), Icon);
}
