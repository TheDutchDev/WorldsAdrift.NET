namespace WorldsAdrift.Domain.Crafting;

/// <summary>
/// Divides points over the qualities of a new design. A design that is very good at something is bad at the rest. This is how
/// players of the original game described it, and their examples add up to these totals.
/// </summary>
internal sealed class StatRoller(Random random)
{
    private const float Worst = 5;
    private const float Best = 100;

    /// <summary>How many times as large the share of one quality can be as that of another.</summary>
    private const float LargestShare = 5;

    public IReadOnlyDictionary<string, float> Roll(IReadOnlyList<string> stats, int points)
    {
        while (true)
        {
            float[] shares = [.. stats.Select(_ => float.Lerp(1, LargestShare, random.NextSingle()))];
            float[] values = [.. shares.Select(share => share / shares.Sum() * points)];
            if (Array.TrueForAll(values, value => value is >= Worst and <= Best))
            {
                return stats.Zip(values).ToDictionary(pair => pair.First, pair => pair.Second);
            }
        }
    }
}
