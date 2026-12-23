namespace WorldsAdrift.Domain.Crafting;

/// <summary>The features of an engine, wing or gun of which no two are the same.</summary>
/// <param name="Rarity">How good it is.</param>
/// <param name="Modules">The shape of each of its modules.</param>
/// <param name="Stats">Its qualities, from 0 to 100.</param>
public sealed record Design(Rarity Rarity, IReadOnlyDictionary<string, string> Modules, IReadOnlyDictionary<string, int> Stats)
{
    private const int WorstStat = 0;
    private const int BestStat = 100;

    public bool IsSameAs(Design? other) =>
        other is not null && Rarity == other.Rarity && IsSame(Modules, other.Modules) && IsSame(Stats, other.Stats);

    /// <summary>A cipher cannot add a quality that the design does not have.</summary>
    public Design With(Cipher cipher) => this with
    {
        Stats = Stats.ToDictionary(
            stat => stat.Key,
            stat => Math.Clamp(stat.Value + cipher.Changes.GetValueOrDefault(stat.Key), WorstStat, BestStat)),
    };

    private static bool IsSame<TValue>(IReadOnlyDictionary<string, TValue> one, IReadOnlyDictionary<string, TValue> other) =>
        one.Count == other.Count
        && one.All(entry => other.TryGetValue(entry.Key, out TValue? value) && EqualityComparer<TValue>.Default.Equals(value, entry.Value));
}
