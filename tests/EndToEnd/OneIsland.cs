using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.EndToEnd;

/// <summary>A world with a single island in its middle, which makes positions easy to write down.</summary>
internal sealed class OneIsland : IWorldAtlas
{
    /// <summary>With this tier, a databank teaches 70.</summary>
    private const int Tier = 3;

    public int EdgeLength => 20_000;

    public IReadOnlyList<WeatherWall> Walls { get; } =
        [new WeatherWall(WallKind.WindRift, new WorldPosition(3_000, 0, -9_000), new WorldPosition(3_000, 0, 9_000))];

    public IReadOnlyList<Region> Regions { get; } = [new Region(WorldPosition.Origin, Tier, Culture.Saborian)];

    public IReadOnlyList<Island> Islands { get; } =
    [
        new Island(
            "949069116",
            "Test island",
            WorldPosition.Origin,
            Tier,
            Culture.Saborian,
            Databanks: 5,
            new Dictionary<string, int> { ["iron"] = 6, ["lead"] = 6, ["steel"] = 7 },
            Woods: ["palm", "oak"]),
    ];
}
