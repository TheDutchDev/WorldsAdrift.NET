using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

public sealed class IslandEntity(EntityId id, Island island) : WorldEntity(id, island.Prefab, island.Position), IScannable
{
    public Island Island { get; } = island;

    /// <summary>What there is on it, in the world. Null until somebody came near for the first time.</summary>
    public IslandLayout? Layout { get; private set; }

    public List<DatabankEntity> Databanks { get; } = [];

    /// <summary>Where players appear, if there is something for that.</summary>
    public ShelterEntity? Shelter { get; set; }

    /// <summary>Where players appear. Only for an explored island.</summary>
    public WorldPosition Arrival =>
        Shelter?.Inside ?? Layout?.Landing.Position ?? throw new InvalidOperationException($"Nobody has explored '{Island.Name}' yet.");

    public override float ViewDistance => 3000;

    /// <param name="layout">What there is on it, seen from the island.</param>
    public void Explore(IslandLayout layout) => Layout = layout.At(Position);

    /// <summary>The client itself adds how many databanks are left, and how far the nearest is.</summary>
    public ScanText Describe() => new(Island.Name, string.Empty);
}
