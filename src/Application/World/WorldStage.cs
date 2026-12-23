using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World;

/// <summary>Adds, changes and removes entities, and shows every client what its player can see.</summary>
public sealed class WorldStage(GameWorld world, WorldSessions sessions, IComponentStore components, IClientGateway gateway, IEventBus events)
{
    /// <summary>What is in sight stays so until it is this much further away. Otherwise things at the limit would come and go.</summary>
    private const float Persistence = 1.2f;

    /// <summary>Shows everything in sight, beginning with the ground and the player.</summary>
    public void Open(PlayerSession session)
    {
        sessions.Open(session);
        IslandEntity island = world.NearestIsland(session.Player.Position);
        IEnumerable<WorldEntity?> ground = IsInSight(session, island) ? [island, island.Shelter] : [];
        IEnumerable<WorldEntity> deck = world.ShipAt(session.Player.Position) is { } ship ? [ship, .. ship.Parts] : [];
        foreach (WorldEntity entity in ground.OfType<WorldEntity>().Concat(deck).Append(session.Player))
        {
            Show(session, entity);
        }

        LookAround(session);
    }

    /// <summary>Shows what came within sight of the player, and hides what is too far away by now.</summary>
    public void LookAround(PlayerSession session)
    {
        foreach (WorldEntity entity in world.Entities)
        {
            bool wasInSight = session.Knows(entity);
            bool isInSight = IsInSight(session, entity);
            if (isInSight && !wasInSight)
            {
                Show(session, entity);
            }
            else if (wasInSight && !isInSight)
            {
                Hide(session, entity);
            }
        }
    }

    public TEntity Add<TEntity>(Func<EntityId, TEntity> create) where TEntity : WorldEntity
    {
        TEntity entity = world.Add(create);
        foreach (PlayerSession session in sessions.All.Where(session => IsInSight(session, entity)))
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
        foreach (PlayerSession session in sessions.All)
        {
            Hide(session, entity);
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

    /// <summary>What belongs to something else is in sight together with it. Heights do not matter, so nothing vanishes above or below.</summary>
    private static bool IsInSight(PlayerSession session, WorldEntity entity)
    {
        WorldEntity whole = entity;
        while (whole.Anchor is { } anchor)
        {
            whole = anchor;
        }

        float limit = whole.ViewDistance * (session.Knows(whole) ? Persistence : 1);
        return float.IsPositiveInfinity(limit) || whole.Position.HorizontalDistanceTo(session.Player.Position) <= limit;
    }

    private void Show(PlayerSession session, WorldEntity entity)
    {
        if (session.Await(entity) is { } prefab)
        {
            gateway.LoadPrefab(session.Client, prefab);
        }

        ShowReady(session);
    }

    private void Hide(PlayerSession session, WorldEntity entity)
    {
        if (session.Forget(entity))
        {
            gateway.RemoveEntity(session.Client, entity.Id);
        }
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
