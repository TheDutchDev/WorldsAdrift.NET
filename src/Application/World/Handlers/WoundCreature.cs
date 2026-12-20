using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class WoundCreature(
    WorldStage stage,
    CreatureMoods moods,
    ICreatureProtocol protocol,
    IEventBus events,
    IWorldEventQueue queue,
    CreatureOptions options,
    ResourceOptions resources)
    : IEventHandler<BulletHit>
{
    public void Handle(BulletHit @event)
    {
        if (@event.Target is not CreatureEntity { IsAlive: true } creature)
        {
            return;
        }

        creature.Wound(@event.Damage);
        stage.Update(creature, protocol.DescribeHealth(creature));
        moods.Provoke(creature, @event.Session.Player);
        if (!creature.IsAlive)
        {
            Die(creature);
        }
    }

    private void Die(CreatureEntity creature)
    {
        creature.Temper.Forgive();
        creature.Herd.Lose(creature);
        stage.Update(creature, protocol.DescribeDeath(creature));
        events.Publish(new CameLoose(creature.Id, creature.Body, new BodyMotion(
            creature.Position, creature.Rotation, creature.Flight.Velocity, Spin: Vector3.Zero, IsAtRest: false)));
        queue.EnqueueAfter(resources.DebrisLifetime, new DebrisDue(creature));
        queue.EnqueueAfter(options.TimeToReplace, new CreatureDue(creature.Herd));
    }
}
