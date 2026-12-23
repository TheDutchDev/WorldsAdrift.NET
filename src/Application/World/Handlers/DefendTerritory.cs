using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Some creatures attack whoever comes close. Those that live in trees attack whoever cuts those.</summary>
public sealed class DefendTerritory(GameWorld world, WorldSessions sessions, CreatureMoods moods, IPhysicsEngine physics)
    : IEventHandler<PhysicsDue>, IEventHandler<EntityShot>
{
    /// <summary>In metres. A guess.</summary>
    private const float TreeTerritory = 15;

    public void Handle(PhysicsDue @event)
    {
        foreach (CreatureEntity creature in Peaceful.Where(creature => creature.Species.TerritoryRadius > 0))
        {
            if (sessions.All.Select(session => session.Player).FirstOrDefault(player => IsIntruder(player, creature)) is { } intruder)
            {
                moods.Provoke(creature, intruder);
            }
        }
    }

    public void Handle(EntityShot @event)
    {
        if (@event.Target is not StandingTreeEntity tree)
        {
            return;
        }

        foreach (CreatureEntity creature in Peaceful.Where(creature =>
            creature.Species.Habitat == Habitat.Trees && (creature.Position - tree.Position).Length() < TreeTerritory))
        {
            moods.Provoke(creature, @event.Session.Player);
        }
    }

    private IEnumerable<CreatureEntity> Peaceful =>
        world.Entities.OfType<CreatureEntity>().Where(creature => creature is { IsAlive: true, Temper.IsAngry: false });

    private bool IsIntruder(PlayerEntity player, CreatureEntity creature) =>
        player.Health.IsAlive
        && (player.Position - creature.Position).Length() < creature.Species.TerritoryRadius
        && !physics.IsBlocked(creature.Position, player.Position);
}
