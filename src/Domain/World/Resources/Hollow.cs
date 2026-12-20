using System.Numerics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>A place inside a rock that holds a piece of metal or a shard, seen from the rock.</summary>
public sealed record Hollow(Vector3 Position, Quaternion Rotation);
