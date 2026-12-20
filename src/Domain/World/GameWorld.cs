using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>Everything that exists. The client treats ids below 1 as invalid, so the islands start at 1.</summary>
public sealed class GameWorld
{
    private readonly Dictionary<EntityId, WorldEntity> _entities = [];
    private readonly IWorldAtlas _atlas;
    private long _lastId;

    /// <param name="atlas">The map.</param>
    /// <param name="startingIsland">The id of the island where new players begin, or null for the one that was made for that.</param>
    public GameWorld(IWorldAtlas atlas, string? startingIsland = null)
    {
        _atlas = atlas;
        Islands = [.. atlas.Islands.Select(island => Add(id => new IslandEntity(id, island)))];
        StartingIsland = Islands.FirstOrDefault(island => island.Island.Id == startingIsland)
            ?? Islands.FirstOrDefault(island => island.Island.IsHaven)
            ?? Islands[0];
    }

    public IReadOnlyList<IslandEntity> Islands { get; }

    public IslandEntity StartingIsland { get; }

    public IReadOnlyCollection<WorldEntity> Entities => _entities.Values;

    public Region RegionOf(WorldPosition position) => _atlas.Regions.MinBy(region => position.HorizontalDistanceTo(region.Centre))!;

    public IslandEntity NearestIsland(WorldPosition position) => Islands.MinBy(island => position.HorizontalDistanceTo(island.Position))!;

    public TEntity Add<TEntity>(Func<EntityId, TEntity> create) where TEntity : WorldEntity
    {
        TEntity entity = create(new EntityId(++_lastId));
        _entities.Add(entity.Id, entity);
        return entity;
    }

    public WorldEntity? Find(EntityId id) => _entities.GetValueOrDefault(id);

    public bool Contains(WorldEntity entity) => _entities.ContainsKey(entity.Id);

    public void Remove(WorldEntity entity) => _entities.Remove(entity.Id);
}
