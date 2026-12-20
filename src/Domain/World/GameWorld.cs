using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World;

/// <summary>Everything that exists. The client treats ids below 1 as invalid, so the island starts at 1.</summary>
public sealed class GameWorld
{
    private readonly Dictionary<EntityId, WorldEntity> _entities = [];
    private long _lastId;

    public GameWorld(Prefab islandPrefab, WorldPosition spawnPoint)
    {
        SpawnPoint = spawnPoint;
        Island = Add(id => new IslandEntity(id, islandPrefab, WorldPosition.Origin));
    }

    /// <summary>Where players begin, and where they come back after dying.</summary>
    public WorldPosition SpawnPoint { get; }

    public IslandEntity Island { get; }

    public IReadOnlyCollection<WorldEntity> Entities => _entities.Values;

    public PlayerEntity CreatePlayer(
        EntityId id, Character character, Inventory inventory, Knowledge knowledge, HullDesigns hullDesigns) =>
        new(id, character, SpawnPoint, inventory, knowledge, hullDesigns);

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
