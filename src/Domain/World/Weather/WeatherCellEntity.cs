namespace WorldsAdrift.Domain.World.Weather;

/// <summary>An invisible entity that tells about the weather in one square region.</summary>
public sealed class WeatherCellEntity(EntityId id, WorldPosition corner, Breeze breeze)
    : WorldEntity(id, new Prefab("WeatherCell"), corner)
{
    /// <summary>The length of its sides, in metres. The client uses the same.</summary>
    public const int Size = 500;

    /// <summary>Enough for the farthest corner of the regions that are kept around a player.</summary>
    public override float ViewDistance => 3000;

    public Breeze Breeze { get; } = breeze;
}
