using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.Trees;

namespace WorldsAdrift.Physics;

/// <summary>Finds the first thing on a line.</summary>
/// <param name="ignored">What does not count.</param>
internal struct FirstHitSearch(CollidableReference? ignored) : IRayHitHandler
{
    public CollidableReference? Hit { get; private set; }

    /// <summary>How far along the line it is, from 0 to 1.</summary>
    public float Share { get; private set; }

    public readonly bool AllowTest(CollidableReference collidable) => ignored is not { } reference || reference.Packed != collidable.Packed;

    public readonly bool AllowTest(CollidableReference collidable, int childIndex) => AllowTest(collidable);

    public void OnRayHit(in RayData ray, ref float maximumT, float t, in Vector3 normal, CollidableReference collidable, int childIndex)
    {
        maximumT = t;
        Share = t;
        Hit = collidable;
    }
}
