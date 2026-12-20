using System.Numerics;

namespace WorldsAdrift.Domain.World.Physics;

/// <param name="Name">The name under which the game data knows it.</param>
/// <param name="Mass">In kilograms.</param>
/// <param name="Drag">The part of its speed that the air takes away every second.</param>
/// <param name="Friction">How much it resists sliding over the ground. 0 is ice.</param>
/// <param name="Parts">Together these form the body.</param>
public sealed record BodyModel(string Name, float Mass, float Drag, float Friction, IReadOnlyList<CollisionPart> Parts)
{
    /// <summary>The part of its spin that it loses every second.</summary>
    public float SpinDrag { get; init; } = 0.05f;

    /// <summary>Where it is in balance, seen from the origin of the body. Every part is equally dense.</summary>
    public Vector3 Centre => Parts.Aggregate(Vector3.Zero, (sum, part) => sum + (part.Position * part.Volume)) / Parts.Sum(part => part.Volume);
}
