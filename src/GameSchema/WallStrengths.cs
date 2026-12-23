using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.GameSchema;

/// <summary>Tells the client how strong the walls are, under the names that it knows.</summary>
internal static class WallStrengths
{
    public static IReadOnlyDictionary<string, float> All { get; } = Describe();

    private static Dictionary<string, float> Describe()
    {
        Dictionary<string, float> strengths = new()
        {
            ["windRiftVerticalWindMultiplier"] = WallForce.Of(WallKind.WindRift).Lift,
            ["windRiftHorizontalWindMultiplier"] = WallForce.Of(WallKind.WindRift).Wind,
            ["stormRiftWindMultiplier"] = WallForce.Of(WallKind.StormRift).Wind,
            ["sandstormWindMultiplier"] = WallForce.Of(WallKind.SandStorm).Wind,
            ["worldEndWallWindMultiplier"] = WallForce.Of(WallKind.WorldEnd).Wind,
        };
        Add(strengths, "windRift", WallForce.Of(WallKind.WindRift));
        Add(strengths, "stormRift", WallForce.Of(WallKind.StormRift));
        Add(strengths, "sandstorm", WallForce.Of(WallKind.SandStorm));
        Add(strengths, "worldEndWall", WallForce.Of(WallKind.WorldEnd));
        return strengths;
    }

    private static void Add(Dictionary<string, float> strengths, string wall, WallForce force)
    {
        Add(strengths, $"{wall}GustSmall", force.Small);
        Add(strengths, $"{wall}GustBig", force.Big);
        if (force.Twist is { } twist)
        {
            strengths[$"{wall}TorqueLerpFactor"] = Twist.Eagerness;
            strengths[$"{wall}TorqueChangeMinTime"] = twist.ShortestPhase;
            strengths[$"{wall}TorqueChangeMaxTime"] = twist.LongestPhase;
            strengths[$"{wall}MinTorque"] = twist.Least;
            strengths[$"{wall}MaxTorque"] = twist.Most;
            strengths[$"{wall}TorqueDampeningZoneStart"] = Twist.EasingFrom;
            strengths[$"{wall}TorqueDampeningZoneEnd"] = Twist.EasingTo;
        }
    }

    private static void Add(Dictionary<string, float> strengths, string kind, Gust gust)
    {
        strengths[$"{kind}Strength"] = gust.Strength;
        strengths[$"{kind}MinTime"] = gust.ShortestPause;
        strengths[$"{kind}MaxTime"] = gust.LongestPause;
    }
}
