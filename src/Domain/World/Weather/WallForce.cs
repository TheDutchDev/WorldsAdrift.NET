namespace WorldsAdrift.Domain.World.Weather;

/// <summary>
/// How strong a kind of wall is. The original server sent these numbers to the client, but they were never published. With these,
/// a ship needs about as much as players of the original wrote: engines with 60 power together for a wind rift, and 120 for a
/// storm.
/// </summary>
/// <param name="Wind">In metres per second. A wind rift blows away from its middle, the others blow along the wall.</param>
/// <param name="Lift">How fast the air goes up, in metres per second.</param>
/// <param name="Small">The usual gusts.</param>
/// <param name="Big">The gusts that come now and then.</param>
/// <param name="Twist">How it turns ships, or null when it does not.</param>
public sealed record WallForce(float Wind, float Lift, Gust Small, Gust Big, Twist? Twist)
{
    private static readonly Dictionary<WallKind, WallForce> Known = new()
    {
        [WallKind.WindRift] = new WallForce(11, -4, new Gust(500, 2, 5), new Gust(1600, 6, 14), Twist: null),
        [WallKind.StormRift] = new WallForce(15, 0, new Gust(650, 1.5f, 4), new Gust(1900, 5, 12), new Twist(1000, 4000, 3, 8)),
        [WallKind.SandStorm] = new WallForce(21, 0, new Gust(1000, 1, 3), new Gust(2900, 4, 10), new Twist(2000, 8000, 2, 6)),
        [WallKind.WorldEnd] = new WallForce(150, 0, new Gust(20_000, 1, 2), new Gust(60_000, 2, 5), new Twist(40_000, 120_000, 1, 3)),
    };

    public static WallForce Of(WallKind kind) => Known[kind];
}
