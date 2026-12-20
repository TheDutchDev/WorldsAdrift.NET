using System.Numerics;

namespace WorldsAdrift.Domain.World;

/// <summary>Where something is, seen from something else.</summary>
public sealed record LocalPlace(Vector3 Position, Quaternion Rotation);
