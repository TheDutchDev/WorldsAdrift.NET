using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>An ancient machine that teaches everyone who scans it something, but only once.</summary>
public sealed class DatabankEntity(EntityId id, DatabankId databank, IslandEntity island, PrefabSpot spot)
    : WorldEntity(id, new Prefab(spot.Prefab), spot.Position, spot.Rotation), IScannable
{
    public DatabankId Databank { get; } = databank;

    public IslandEntity Island { get; } = island;

    public ScanText Describe() => new("Ancient Databank", "Holds knowledge of those who lived here before.");
}
