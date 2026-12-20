using System.Numerics;

namespace WorldsAdrift.Domain.World.Physics;

/// <summary>What something is being moved and turned with, around its centre of mass.</summary>
/// <param name="Force">In newton.</param>
/// <param name="Torque">In newton metre, around each axis of the world.</param>
public readonly record struct Push(Vector3 Force, Vector3 Torque);
