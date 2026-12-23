using System.Numerics;
using Improbable.Collections;
using Improbable.Corelibrary.Math;
using Improbable.Math;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal static class PositionConversions
{
    /// <summary>The client stores transforms with 12 bits after the point.</summary>
    private const double FixedPointScale = 1 << 12;

    public static FixedPointVector3 ToFixedPoint(this WorldPosition position) =>
        new([ToFixedPoint(position.X), ToFixedPoint(position.Y), ToFixedPoint(position.Z)]);

    public static Coordinates ToCoordinates(this WorldPosition position) => new(position.X, position.Y, position.Z);

    public static WorldPosition ToPosition(this Coordinates position) => new(position.X, position.Y, position.Z);

    public static Vector3f ToVector3f(this WorldPosition position) => new((float)position.X, (float)position.Y, (float)position.Z);

    public static Vector3f ToGame(this Vector3 distance) => new(distance.X, distance.Y, distance.Z);

    public static Vector3 ToVector3(this Vector3d distance) => new((float)distance.X, (float)distance.Y, (float)distance.Z);

    public static Vector3 ToVector3(this Vector3f distance) => new(distance.X, distance.Y, distance.Z);

    public static WorldPosition ToPosition(this FixedPointVector3 position) => new(
        position.fixedPointValues[0] / FixedPointScale,
        position.fixedPointValues[1] / FixedPointScale,
        position.fixedPointValues[2] / FixedPointScale);

    private static long ToFixedPoint(double value) => (long)(value * FixedPointScale);
}
