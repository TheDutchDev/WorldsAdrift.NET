namespace WorldsAdrift.Domain.World.Weather;

/// <summary>What a wall does somewhere.</summary>
/// <param name="Wall">The wall.</param>
/// <param name="Distance">How far it is to its middle line, in metres.</param>
public sealed record Squall(WeatherWall Wall, float Distance)
{
    /// <summary>From lightning, in metres to the middle line.</summary>
    private const float LightningReach = 300;

    /// <summary>From 0 to 1.</summary>
    public float Intensity => WeatherWall.IntensityAt(Distance);

    public bool HasLightning => Wall.Kind == WallKind.StormRift && Distance < LightningReach;
}
