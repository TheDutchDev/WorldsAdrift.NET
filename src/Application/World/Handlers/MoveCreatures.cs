using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets creatures fly around. They wait while nobody is there to see them.</summary>
public sealed class MoveCreatures(
    GameWorld world,
    WorldSessions sessions,
    WorldStage stage,
    Habitats habitats,
    CreatureMoods moods,
    IPhysicsEngine physics,
    IMotionProtocol protocol)
    : IEventHandler<PhysicsDue>
{
    private const float SecondsToLookAhead = 1.2f;

    public void Handle(PhysicsDue @event)
    {
        foreach (CreatureEntity creature in world.Entities.OfType<CreatureEntity>().Where(IsWatched))
        {
            moods.Cool(creature, @event.Elapsed);
            if (!creature.Temper.IsAngry && NeedsDestination(creature))
            {
                SendOff(creature);
            }

            creature.Fly(@event.Elapsed);
            stage.Update(creature, protocol.Describe(creature, isAtRest: false));
        }
    }

    private bool IsWatched(CreatureEntity creature) =>
        creature.IsAlive && sessions.All.Any(session => session.Sees(creature));

    private bool NeedsDestination(CreatureEntity creature) =>
        creature.Flight.IsOver(creature.Position)
        || physics.IsBlocked(creature.Position, creature.Position + (creature.Flight.Velocity * SecondsToLookAhead));

    private void SendOff(CreatureEntity creature)
    {
        WorldPosition destination = habitats.DestinationOf(creature);
        creature.Flight.GoTo(destination);
        if (creature.Herd.IsLedBy(creature))
        {
            creature.Herd.Destination = destination;
        }
    }
}
