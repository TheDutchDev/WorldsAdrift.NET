using System.Numerics;

namespace WorldsAdrift.Domain.World;

/// <summary>Where something is, seen from something else.</summary>
public sealed record LocalPlace(Vector3 Position, Quaternion Rotation)
{
    /// <summary>Where that is, seen from what this place itself is seen from.</summary>
    /// <param name="place">A place that is seen from here.</param>
    public LocalPlace Then(LocalPlace place) => new(Position + Vector3.Transform(place.Position, Rotation), Rotation * place.Rotation);
}
