namespace WorldsAdrift.Domain.World;

public sealed class IslandEntity(EntityId id, Prefab prefab, WorldPosition position) : WorldEntity(id, prefab, position), IScannable
{
    public List<DatabankEntity> Databanks { get; } = [];

    /// <summary>The client itself adds how many databanks are left, and how far the nearest is.</summary>
    public ScanText Describe() => new("Island", string.Empty);
}
