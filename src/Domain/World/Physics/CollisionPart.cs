using System.Numerics;

namespace WorldsAdrift.Domain.World.Physics;

/// <param name="Shape">What it looks like to other things.</param>
/// <param name="Position">Its centre, seen from the origin of the body.</param>
/// <param name="Rotation">Its rotation, seen from the body.</param>
/// <param name="Size">Its width, height and depth.</param>
public sealed record CollisionPart(CollisionShape Shape, Vector3 Position, Quaternion Rotation, Vector3 Size)
{
    /// <summary>Only used to divide the mass, so the round ends of a capsule are not worth an exact formula.</summary>
    public float Volume => Size.X * Size.Y * Size.Z;

    /// <summary>The corners of the space it takes, seen from the origin of the body.</summary>
    public IEnumerable<Vector3> Corners =>
        from x in Sides
        from y in Sides
        from z in Sides
        select Position + Vector3.Transform(Size / 2 * new Vector3(x, y, z), Rotation);

    private static float[] Sides { get; } = [-1, 1];

    /// <summary>The smallest box around those points.</summary>
    public static CollisionPart Around(IReadOnlyList<Vector3> points)
    {
        Vector3 lowest = points.Aggregate(Vector3.Min);
        Vector3 highest = points.Aggregate(Vector3.Max);
        return new CollisionPart(CollisionShape.Box, (lowest + highest) / 2, Quaternion.Identity, highest - lowest);
    }

    /// <summary>The same part, seen from what that place is seen from.</summary>
    public CollisionPart At(LocalPlace place)
    {
        LocalPlace moved = place.Then(new LocalPlace(Position, Rotation));
        return this with { Position = moved.Position, Rotation = moved.Rotation };
    }
}
