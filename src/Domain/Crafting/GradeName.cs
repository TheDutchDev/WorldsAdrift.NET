namespace WorldsAdrift.Domain.Crafting;

/// <summary>A part of a name that a design earns with its qualities.</summary>
/// <param name="Name">The word or letter.</param>
/// <param name="Least">What the design needs at least.</param>
public sealed record GradeName(string Name, IReadOnlyDictionary<string, int> Least)
{
    private const char FirstLetter = 'A';
    private const char LastLetter = 'Z';

    /// <summary>Whether it is for designs with a wooden casing. Null when it is for all.</summary>
    public bool? IsWooden { get; init; }

    /// <summary>The shapes that go with it.</summary>
    public IReadOnlyDictionary<string, string> Modules { get; init; } = new Dictionary<string, string>();

    /// <summary>Tells how much better the design is than it needs to be, from A.</summary>
    public char LetterFor(IReadOnlyDictionary<string, int> stats) =>
        (char)(FirstLetter + Math.Min(Least.Sum(need => stats.GetValueOrDefault(need.Key) - need.Value), LastLetter - FirstLetter));

    public bool Fits(CasingName casing, IReadOnlyDictionary<string, int> stats) =>
        (IsWooden is null || IsWooden == casing.IsWooden) && Least.All(need => stats.GetValueOrDefault(need.Key) >= need.Value);
}
