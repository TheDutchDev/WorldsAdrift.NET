namespace WorldsAdrift.Domain.Crafting;

/// <summary>The first word in the name of a design.</summary>
/// <param name="Name">The word.</param>
public sealed record CasingName(string Name)
{
    /// <summary>What a design with this name is best at. Empty when that does not matter.</summary>
    public IReadOnlyList<string> BestStats { get; init; } = [];

    public bool IsWooden { get; init; }
}
