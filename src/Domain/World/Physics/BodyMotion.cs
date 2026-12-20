using System.Numerics;

namespace WorldsAdrift.Domain.World.Physics;

/// <param name="Position">Where the origin of the body is.</param>
/// <param name="Rotation">How it is turned.</param>
/// <param name="Velocity">In metres per second.</param>
/// <param name="Spin">In radians per second, around each axis.</param>
/// <param name="IsAtRest">Whether it stays there until something touches it.</param>
public sealed record BodyMotion(WorldPosition Position, Quaternion Rotation, Vector3 Velocity, Vector3 Spin, bool IsAtRest)
{
    private const float SlowestSpeed = 0.05f;
    private const float SlowestSpin = 0.02f;

    /// <summary>Whether nobody would see it move.</summary>
    public bool IsStill => Velocity.Length() < SlowestSpeed && Spin.Length() < SlowestSpin;

    /// <summary>Something that is about to move.</summary>
    public static BodyMotion Still(WorldPosition position, Quaternion rotation) =>
        new(position, rotation, Vector3.Zero, Vector3.Zero, IsAtRest: false);
}
