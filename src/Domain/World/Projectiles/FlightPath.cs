using System.Numerics;

namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>The short straight line along which something flew.</summary>
public readonly record struct FlightPath(WorldPosition From, WorldPosition To)
{
    /// <summary>Returns the part of the path, from 0 to 1, after which it is closest to the place.</summary>
    public float ShareTo(WorldPosition place)
    {
        Vector3 path = To - From;
        float length = path.LengthSquared();
        return length == 0 ? 0 : Math.Clamp(Vector3.Dot(place - From, path) / length, 0, 1);
    }

    public WorldPosition At(float share) => From + ((To - From) * share);

    public bool ComesWithin(float distance, WorldPosition place) => (At(ShareTo(place)) - place).Length() <= distance;
}
