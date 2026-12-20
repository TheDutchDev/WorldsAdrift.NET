using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.Trees;

namespace WorldsAdrift.Physics;

/// <summary>Finds out whether a line hits anything. It does not matter what.</summary>
internal struct ObstacleSearch : IRayHitHandler
{
    public bool IsBlocked { get; private set; }

    public readonly bool AllowTest(CollidableReference collidable) => !IsBlocked;

    public readonly bool AllowTest(CollidableReference collidable, int childIndex) => !IsBlocked;

    public void OnRayHit(in RayData ray, ref float maximumT, float t, in Vector3 normal, CollidableReference collidable, int childIndex)
    {
        IsBlocked = true;
        maximumT = t;
    }
}
