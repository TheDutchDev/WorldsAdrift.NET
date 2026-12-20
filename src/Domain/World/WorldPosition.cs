using System.Numerics;

namespace WorldsAdrift.Domain.World;

/// <summary>A position in metres.</summary>
public readonly record struct WorldPosition(double X, double Y, double Z)
{
    public static WorldPosition Origin => default;

    public static WorldPosition operator +(WorldPosition position, Vector3 distance) =>
        new(position.X + distance.X, position.Y + distance.Y, position.Z + distance.Z);

    public static Vector3 operator -(WorldPosition to, WorldPosition from) =>
        new((float)(to.X - from.X), (float)(to.Y - from.Y), (float)(to.Z - from.Z));

    public float HorizontalDistanceTo(WorldPosition other) => ((other - this) with { Y = 0 }).Length();
}
