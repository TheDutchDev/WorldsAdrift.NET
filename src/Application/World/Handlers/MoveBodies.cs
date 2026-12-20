using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class MoveBodies(GameWorld world, WorldStage stage, IPhysicsEngine physics, IMotionProtocol protocol)
    : IEventHandler<PhysicsDue>
{
    public void Handle(PhysicsDue @event)
    {
        foreach ((EntityId id, BodyMotion motion) in physics.Advance(@event.Elapsed))
        {
            if (world.Find(id) is { } entity)
            {
                entity.MoveTo(motion.Position, motion.Rotation, @event.Elapsed);

                // Clients draw the path of a ship from fewer and more detailed messages.
                if (entity is not ShipEntity)
                {
                    stage.Update(entity, protocol.Describe(entity, motion.IsAtRest));
                }
            }
        }
    }
}
