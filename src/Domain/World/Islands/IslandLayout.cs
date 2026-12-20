namespace WorldsAdrift.Domain.World.Islands;

/// <summary>What grows and lies on an island.</summary>
public sealed record IslandLayout(
    IReadOnlyList<PrefabSpot> Trees,
    IReadOnlyList<MetalDepositSpot> MetalDeposits,
    IReadOnlyList<Spot> FuelDeposits,
    IReadOnlyList<PrefabSpot> Chests,
    IReadOnlyList<PrefabSpot> Databanks)
{
    public static IslandLayout Empty { get; } = new([], [], [], [], []);
}
