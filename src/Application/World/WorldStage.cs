using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Adds, changes and removes entities, and keeps every client informed.</summary>
public sealed class WorldStage(GameWorld world, WorldSessions sessions, IComponentStore components, IClientGateway gateway, IEventBus events)
{
    /// <summary>Shows everything that exists, beginning with the ground and the player.</summary>
    public void Open(PlayerSession session)
    {
        sessions.Open(session);
        IEnumerable<WorldEntity> first = [world.Island, session.Player];
        foreach (WorldEntity entity in first.Union(world.Entities))
        {
            Show(session, entity);
        }
    }

    public TEntity Add<TEntity>(Func<EntityId, TEntity> create) where TEntity : WorldEntity
    {
        TEntity entity = world.Add(create);
        foreach (PlayerSession session in sessions.All)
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
        foreach (PlayerSession session in sessions.All.Where(session => session.Forget(entity)))
        {
            gateway.RemoveEntity(session.Client, entity.Id);
        }

        events.Publish(new EntityRemoved(entity.Id));
    }

    public void CompleteLoading(PlayerSession session, Prefab prefab)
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
    public void Relay(PlayerSession sender, WorldEntity entity, ComponentPayload update) =>
        Update(entity, update, sessions.All.Where(session => session != sender));

    private void Update(WorldEntity entity, ComponentPayload update, IEnumerable<PlayerSession> audience)
    {
        components.Apply(entity, update);
        foreach (PlayerSession session in audience.Where(session => session.Sees(entity)))
        {
            gateway.UpdateComponent(session.Client, entity.Id, update);
        }
    }

    private void Show(PlayerSession session, WorldEntity entity)
    {
        if (session.Await(entity) is { } prefab)
        {
            gateway.LoadPrefab(session.Client, prefab);
        }

        ShowReady(session);
    }

    private void ShowReady(PlayerSession session)
    {
        foreach (WorldEntity entity in session.TakeReady())
        {
            IReadOnlyList<ComponentId> authority = entity.IsControlledBy(session.Player) ? components.OwnedByClient(entity) : [];
            gateway.AddEntity(
                session.Client,
                new EntitySnapshot(entity.Id, session.PrefabOf(entity), components.Snapshot(entity), authority));
        }
    }
}
