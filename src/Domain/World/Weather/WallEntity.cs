namespace WorldsAdrift.Domain.World.Weather;

/// <summary>Shows a wall. The client draws it and lets it blow.</summary>
/// <param name="id">The id of the entity.</param>
/// <param name="number">Every wall has another one.</param>
/// <param name="wall">What it shows.</param>
public sealed class WallEntity(EntityId id, int number, WeatherWall wall) : WorldEntity(id, new Prefab("wallsegment"), wall.Middle)
{
    public int Number { get; } = number;

    public WeatherWall Wall { get; } = wall;

    /// <summary>Everyone can see from afar what surrounds them.</summary>
    public override float ViewDistance => float.PositiveInfinity;
}
