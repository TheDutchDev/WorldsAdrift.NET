using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>One connected program, the prefabs it has loaded and the entities it can see.</summary>
public abstract class WorldSession(ClientId client)
{
    private readonly HashSet<Prefab> _requested = [];
    private readonly HashSet<Prefab> _loaded = [];
    private readonly Dictionary<EntityId, WorldEntity> _visible = [];
    private readonly List<WorldEntity> _waiting = [];

    public ClientId Client { get; } = client;

    /// <summary>While true, entities appear strictly in the order in which they were added.</summary>
    protected virtual bool KeepsOrder => false;

    public bool Sees(WorldEntity entity) => _visible.ContainsKey(entity.Id);

    public WorldEntity? FindEntity(EntityId id) => _visible.GetValueOrDefault(id);

    /// <summary>What the entity looks like to this program.</summary>
    public abstract Prefab PrefabOf(WorldEntity entity);

    /// <summary>Which components of the entity this program decides about, or null for none.</summary>
    public abstract ComponentOwner? RoleFor(WorldEntity entity);

    /// <summary>Makes an entity wait for its prefab. Returns that prefab when the program still has to be asked to load it.</summary>
    public Prefab? Await(WorldEntity entity)
    {
        _waiting.Add(entity);
        Prefab prefab = PrefabOf(entity);
        return _requested.Add(prefab) ? prefab : null;
    }

    public void CompleteLoading(Prefab prefab) => _loaded.Add(prefab);

    /// <summary>Returns the waiting entities that can appear now. A prefab that is slow to load does not hold up the others.</summary>
    public IReadOnlyList<WorldEntity> TakeReady()
    {
        List<WorldEntity> ready = [];
        foreach (WorldEntity entity in _waiting.ToList())
        {
            if (_loaded.Contains(PrefabOf(entity)))
            {
                _waiting.Remove(entity);
                _visible.Add(entity.Id, entity);
                ready.Add(entity);
            }
            else if (KeepsOrder)
            {
                break;
            }
        }

        return ready;
    }

    /// <summary>Returns whether the program could see the entity.</summary>
    public bool Forget(WorldEntity entity)
    {
        _waiting.Remove(entity);
        return _visible.Remove(entity.Id);
    }
}
