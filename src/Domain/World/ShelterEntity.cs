using System.Numerics;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>Something in which players appear.</summary>
/// <param name="id">Identifies the shelter.</param>
/// <param name="prefab">What it looks like.</param>
/// <param name="spot">Where it stands.</param>
/// <param name="floor">Where players can stand inside, seen from the shelter.</param>
public abstract class ShelterEntity(EntityId id, Prefab prefab, Spot spot, Vector3 floor)
    : WorldEntity(id, prefab, spot.Position, spot.Rotation)
{
    /// <summary>Where players appear.</summary>
    public WorldPosition Inside => Position + Vector3.Transform(floor, Rotation);
}
