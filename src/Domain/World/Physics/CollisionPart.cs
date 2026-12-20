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
}
