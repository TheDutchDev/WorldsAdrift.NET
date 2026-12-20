using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>The connection of someone who plays the game, the prefabs that client has loaded and the entities it can see.</summary>
public sealed class PlayerSession(ClientId client, PlayerEntity player)
{
    private readonly HashSet<Prefab> _requested = [];
    private readonly HashSet<Prefab> _loaded = [];
    private readonly Dictionary<EntityId, WorldEntity> _visible = [];
    private readonly List<WorldEntity> _waiting = [];
    private readonly HashSet<EntityId> _awaited = [];

    public ClientId Client { get; } = client;

    public PlayerEntity Player { get; } = player;

    public bool HasEntered => Sees(Player);

    public bool Sees(WorldEntity entity) => _visible.ContainsKey(entity.Id);

    /// <summary>Whether the client sees the entity, or will do so once its prefab is loaded.</summary>
    public bool Knows(WorldEntity entity) => Sees(entity) || _awaited.Contains(entity.Id);

    public WorldEntity? FindEntity(EntityId id) => _visible.GetValueOrDefault(id);

    /// <summary>What the entity looks like to this player.</summary>
    public Prefab PrefabOf(WorldEntity entity) => entity.PrefabSeenBy(Player);

    /// <summary>Makes an entity wait for its prefab. Returns that prefab when the client still has to be asked to load it.</summary>
    public Prefab? Await(WorldEntity entity)
    {
        _waiting.Add(entity);
        _awaited.Add(entity.Id);
        Prefab prefab = PrefabOf(entity);
        return _requested.Add(prefab) ? prefab : null;
    }

    public void CompleteLoading(Prefab prefab) => _loaded.Add(prefab);

    /// <summary>
    /// Returns the waiting entities that can appear now. A prefab that is slow to load does not hold up the others,
    /// except that nothing may overtake the island until the player is there: the player needs ground to stand on.
    /// </summary>
    public IReadOnlyList<WorldEntity> TakeReady()
    {
        List<WorldEntity> ready = [];
        foreach (WorldEntity entity in _waiting.ToList())
        {
            if (_loaded.Contains(PrefabOf(entity)))
            {
                _waiting.Remove(entity);
                _awaited.Remove(entity.Id);
                _visible.Add(entity.Id, entity);
                ready.Add(entity);
            }
            else if (!HasEntered)
            {
                break;
            }
        }

        return ready;
    }

    /// <summary>Returns whether the player could see the entity.</summary>
    public bool Forget(WorldEntity entity)
    {
        if (_awaited.Remove(entity.Id))
        {
            _waiting.Remove(entity);
        }

        return _visible.Remove(entity.Id);
    }
}
