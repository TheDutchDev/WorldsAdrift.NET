using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Adds, changes and removes entities, and keeps every client informed.</summary>
public sealed class WorldStage(GameWorld world, WorldSessions sessions, IComponentStore components, IClientGateway gateway)
{
    /// <summary>Shows everything that exists, beginning with the ground and, when someone is going to play, that player.</summary>
    public void Open(WorldSession session)
    {
        sessions.Open(session);
        IEnumerable<WorldEntity> first = session is PlayerSession { Player: var player } ? [world.Island, player] : [world.Island];
        foreach (WorldEntity entity in first.Union(world.Entities))
        {
            Show(session, entity);
        }
    }

    public TEntity Add<TEntity>(Func<EntityId, TEntity> create) where TEntity : WorldEntity
    {
        TEntity entity = world.Add(create);
        foreach (WorldSession session in sessions.All)
        {
            Show(session, entity);
        }

        return entity;
    }

    public bool Contains(WorldEntity entity) => world.Contains(entity);

    /// <summary>Does nothing when the entity is already gone.</summary>
    public void Remove(WorldEntity entity)
    {
        world.Remove(entity);
        components.Forget(entity.Id);
        foreach (WorldSession session in sessions.All.Where(session => session.Forget(entity)))
        {
            gateway.RemoveEntity(session.Client, entity.Id);
        }
    }

    public void CompleteLoading(WorldSession session, Prefab prefab)
    {
        session.CompleteLoading(prefab);
        ShowReady(session);
    }

    /// <summary>Changes components on the server's behalf.</summary>
    public void Update(WorldEntity entity, params IEnumerable<ComponentPayload> updates)
    {
        foreach (ComponentPayload update in updates)
        {
            Update(entity, update, sessions.All);
        }
    }

    /// <summary>Passes on a change one client made. That client already knows.</summary>
    public void Relay(WorldSession sender, WorldEntity entity, ComponentPayload update) =>
        Update(entity, update, sessions.All.Where(session => session != sender));

    private void Update(WorldEntity entity, ComponentPayload update, IEnumerable<WorldSession> audience)
    {
        components.Apply(entity, update);
        foreach (WorldSession session in audience.Where(session => session.Sees(entity)))
        {
            gateway.UpdateComponent(session.Client, entity.Id, update);
        }
    }

    private void Show(WorldSession session, WorldEntity entity)
    {
        if (session.Await(entity) is { } prefab)
        {
            gateway.LoadPrefab(session.Client, prefab);
        }

        ShowReady(session);
    }

    private void ShowReady(WorldSession session)
    {
        foreach (WorldEntity entity in session.TakeReady())
        {
            IReadOnlyList<ComponentId> authority = session.RoleFor(entity) is { } role ? components.OwnedBy(role, entity) : [];
            gateway.AddEntity(
                session.Client,
                new EntitySnapshot(entity.Id, session.PrefabOf(entity), components.Snapshot(entity), authority));
        }
    }
}
