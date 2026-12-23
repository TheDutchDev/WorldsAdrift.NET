using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Domain.World.Islands;

/// <summary>The map of the world.</summary>
public interface IWorldAtlas
{
    /// <summary>The length of its sides, in metres. Its middle is the origin.</summary>
    int EdgeLength { get; }

    /// <summary>The bad weather between the regions.</summary>
    IReadOnlyList<WeatherWall> Walls { get; }

    IReadOnlyList<Region> Regions { get; }

    IReadOnlyList<Island> Islands { get; }
}
