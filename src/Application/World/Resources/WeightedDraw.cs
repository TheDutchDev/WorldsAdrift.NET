namespace WorldsAdrift.Application.World.Resources;

internal static class WeightedDraw
{
    /// <summary>Draws different entries. Entries with more weight are drawn more often.</summary>
    public static IEnumerable<TEntry> Draw<TEntry>(this Random random, IEnumerable<TEntry> entries, Func<TEntry, int> weight, int count) =>
        entries.OrderByDescending(entry => Math.Pow(random.NextDouble(), 1.0 / weight(entry))).Take(count);
}
