using System.Numerics;

namespace WorldsAdrift.Domain.World.Weather;

/// <summary>A straight piece of bad weather between two regions. It reaches from the ground to far above the islands.</summary>
public sealed record WeatherWall(WallKind Kind, WorldPosition From, WorldPosition To)
{
    /// <summary>How far to each side it reaches, in metres.</summary>
    public const float Reach = 400;

    /// <summary>How far to each side it is at its worst, in metres.</summary>
    private const float Core = 200;

    public WallForce Force => WallForce.Of(Kind);

    /// <summary>In metres.</summary>
    public float Length => From.HorizontalDistanceTo(To);

    public Vector3 Direction => Vector3.Normalize((To - From) with { Y = 0 });

    public WorldPosition Middle => From + ((To - From) / 2);

    /// <summary>From 0 outside of it to 1.</summary>
    public static float IntensityAt(float distance) => Math.Clamp((Reach - distance) / (Reach - Core), 0, 1);

    /// <summary>The place on its middle line that is closest by, at the same height.</summary>
    public WorldPosition NearestTo(WorldPosition position)
    {
        float along = Math.Clamp(Vector3.Dot(position - From, Direction), 0, Length);
        return (From + (Direction * along)) with { Y = position.Y };
    }

    public float DistanceTo(WorldPosition position) => position.HorizontalDistanceTo(NearestTo(position));

    /// <summary>The wind at its worst, in metres per second.</summary>
    public Vector3 WindAt(WorldPosition position)
    {
        Vector3 horizontal = Kind == WallKind.WindRift ? AwayAt(position) : Direction;
        return (horizontal * Force.Wind) with { Y = Force.Lift };
    }

    private Vector3 AwayAt(WorldPosition position)
    {
        Vector3 away = position - NearestTo(position);
        return away.LengthSquared() > 0 ? Vector3.Normalize(away) : Vector3.Zero;
    }
}
