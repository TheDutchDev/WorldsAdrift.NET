using System.Numerics;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>An ancient tower in which the dead come back. The game's files call it an ancient respawner.</summary>
public sealed class RevivalChamberEntity(EntityId id, IslandEntity island, Spot spot)
    : ShelterEntity(id, new Prefab("AncientRespawner"), spot, new Vector3(0, 1, 0)), IScannable
{
    private const int Looks = 5;

    public IslandEntity Island { get; } = island;

    /// <summary>Which rocks and plants surround it.</summary>
    public int Look { get; } = (int)(id.Value % Looks);

    public override float ViewDistance => 1500;

    public ScanText Describe() => new("Revival Chamber", "Brings back those who die nearby.");
}
