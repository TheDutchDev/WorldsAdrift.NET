using System.Numerics;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>The crashed ship in which new players wake up.</summary>
public sealed class WreckEntity(EntityId id, Spot spot)
    : ShelterEntity(id, new Prefab("HavenRuinedShipRespawner"), spot, new Vector3(2, 1.5f, 0));
