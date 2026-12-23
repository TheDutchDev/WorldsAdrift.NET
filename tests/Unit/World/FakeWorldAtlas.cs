using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Unit.World;

/// <summary>One island in the middle of the world, unless a test adds more before the world exists.</summary>
internal sealed class FakeWorldAtlas : IWorldAtlas
{
    public int EdgeLength => 20_000;

    public List<WeatherWall> Walls { get; } = [];

    public List<Region> Regions { get; } = [new Region(WorldPosition.Origin, Tier: 1, Culture.Saborian)];

    public List<Island> Islands { get; } = [IslandAt("island", WorldPosition.Origin)];

    IReadOnlyList<WeatherWall> IWorldAtlas.Walls => Walls;

    IReadOnlyList<Region> IWorldAtlas.Regions => Regions;

    IReadOnlyList<Island> IWorldAtlas.Islands => Islands;

    public static Island IslandAt(string id, WorldPosition position, int tier = 1) => new(
        id, $"The {id}", position, tier, Culture.Saborian, Databanks: 1, new Dictionary<string, int>(), Woods: []);
}
