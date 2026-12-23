namespace WorldsAdrift.Domain.World.Physics;

public enum CollisionShape
{
    Box,

    /// <summary>A cylinder along the y axis with round ends. Its height includes those.</summary>
    Capsule,

    Ball,

    /// <summary>Along the y axis.</summary>
    Cylinder,
}
