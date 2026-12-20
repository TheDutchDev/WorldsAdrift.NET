using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Keeps the physics engine up to date about what there is.</summary>
public sealed class FollowBodies(IPhysicsEngine physics)
    : IEventHandler<ObstacleChanged>, IEventHandler<CameLoose>, IEventHandler<EntityFixed>, IEventHandler<EntityRemoved>
{
    public void Handle(ObstacleChanged @event) =>
        physics.Place(@event.Entity.Id, @event.Body, @event.Entity.Position, @event.Entity.Rotation);

    public void Handle(CameLoose @event) => physics.Drop(@event.Entity, @event.Body, @event.Motion);

    public void Handle(EntityFixed @event) => physics.Remove(@event.Entity.Id);

    public void Handle(EntityRemoved @event) => physics.Remove(@event.Entity);
}
