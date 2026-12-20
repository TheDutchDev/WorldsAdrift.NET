namespace WorldsAdrift.Domain.World;

public sealed class IslandEntity(EntityId id, Prefab prefab, WorldPosition position) : WorldEntity(id, prefab, position);
