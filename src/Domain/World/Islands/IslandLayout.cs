using System.Numerics;

namespace WorldsAdrift.Domain.World.Islands;

/// <summary>What grows, lies and stands on an island.</summary>
public sealed record IslandLayout(
    IReadOnlyList<PrefabSpot> Trees,
    IReadOnlyList<MetalDepositSpot> MetalDeposits,
    IReadOnlyList<Spot> FuelDeposits,
    IReadOnlyList<PrefabSpot> Chests,
    IReadOnlyList<PrefabSpot> Databanks)
{
    public static IslandLayout Empty { get; } = new([], [], [], [], []);

    /// <summary>Where someone can stand who arrives without a shelter.</summary>
    public Spot Landing { get; init; } = Spot.Origin;

    /// <summary>Null on islands where nobody is revived.</summary>
    public Spot? RevivalChamber { get; init; }

    /// <summary>Where the Marauders buried something.</summary>
    public Spot? Treasure { get; init; }

    /// <summary>What shoots at visitors.</summary>
    public IReadOnlyList<PrefabSpot> Turrets { get; init; } = [];

    /// <summary>Translates a layout that is seen from the island to one in the world.</summary>
    public IslandLayout At(WorldPosition island)
    {
        Vector3 distance = island - WorldPosition.Origin;
        return new IslandLayout(
            Move(Trees, distance),
            Move(MetalDeposits, distance),
            Move(FuelDeposits, distance),
            Move(Chests, distance),
            Move(Databanks, distance))
        {
            Turrets = Move(Turrets, distance),
            Landing = Move(Landing, distance),
            RevivalChamber = RevivalChamber is { } chamber ? Move(chamber, distance) : null,
            Treasure = Treasure is { } treasure ? Move(treasure, distance) : null,
        };
    }

    private static IReadOnlyList<TSpot> Move<TSpot>(IReadOnlyList<TSpot> spots, Vector3 distance) where TSpot : Spot =>
        [.. spots.Select(spot => Move(spot, distance))];

    private static TSpot Move<TSpot>(TSpot spot, Vector3 distance) where TSpot : Spot =>
        (TSpot)(spot with { Position = spot.Position + distance });
}
