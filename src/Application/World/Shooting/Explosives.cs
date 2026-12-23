using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>
/// Lets things explode. The further something is from the middle, the less it is harmed. Things that stand behind something else
/// are not harmed at all, but players are.
/// </summary>
public sealed class Explosives(
    GameWorld world,
    IPhysicsEngine physics,
    WorldSessions sessions,
    WorldStage stage,
    IGunProtocol protocol,
    DamageControl damage,
    Infirmary infirmary,
    Truce truce,
    IEventBus events,
    IWorldEventQueue queue)
{
    /// <summary>In metres.</summary>
    private const float DistanceToSurface = 0.2f;

    /// <summary>How long clients need the projectile to show the explosion.</summary>
    private static readonly TimeSpan TimeToFade = TimeSpan.FromSeconds(2);

    public void Explode<TExplosive>(TExplosive explosive, Strike strike) where TExplosive : WorldEntity, IExplosive
    {
        if (explosive.IsSpent)
        {
            return;
        }

        explosive.Explode();
        stage.Update(explosive, protocol.DescribeExplosion(explosive, strike));
        queue.EnqueueAfter(TimeToFade, new DebrisDue(explosive));
        events.Publish(new Exploded(strike));
        HarmPlayers(explosive.Blast, strike);
        HarmThings(explosive.Blast, strike, OutsideOf(explosive, strike));
        HarmCreatures(explosive.Blast, strike.Place);
    }

    private void HarmPlayers(Blast blast, Strike strike)
    {
        foreach (PlayerSession session in sessions.All.ToArray())
        {
            PlayerEntity player = session.Player;
            if (blast.Cause is null || player == blast.Cause || !truce.ProtectsPlayersAt(player.Position))
            {
                infirmary.Harm(session, Share(blast.DamageToPlayers, DistanceTo(player, strike), blast.ReachToPlayers));
            }
        }
    }

    private void HarmThings(Blast blast, Strike strike, WorldPosition outside)
    {
        bool isTruce = blast.Cause is not null && truce.ProtectsPlayersAt(strike.Place);
        foreach (WorldEntity thing in world.Entities.Where(entity => entity.Condition is not null && (entity is TurretEntity || !isTruce)).ToArray())
        {
            int harm = Share(blast.DamageToOthers, DistanceTo(thing, strike), blast.ReachToOthers);
            if (harm > 0 && (thing == strike.Target || !IsSheltered(thing, outside)))
            {
                damage.Harm(thing, harm);
            }
        }
    }

    private void HarmCreatures(Blast blast, WorldPosition place)
    {
        if (sessions.All.FirstOrDefault(session => session.Player == blast.Cause) is not { } cause)
        {
            return;
        }

        foreach (CreatureEntity creature in world.Entities.OfType<CreatureEntity>().ToArray())
        {
            int harm = Share(blast.DamageToOthers, (creature.Position - place).Length(), blast.ReachToOthers);
            if (harm > 0)
            {
                events.Publish(new BulletHit(
                    cause, creature, new BulletImpact(creature.Id, new LocalPlace(Vector3.Zero, Quaternion.Identity), DamageMultiplier: 1), harm));
            }
        }
    }

    /// <summary>Just in front of what was hit, so that this does not shelter everything around it.</summary>
    private static WorldPosition OutsideOf(WorldEntity explosive, Strike strike)
    {
        Vector3 back = explosive.Position - strike.Place;
        Vector3 direction = back == Vector3.Zero ? Vector3.Transform(Vector3.UnitY, explosive.Rotation) : Vector3.Normalize(back);
        return strike.Place + (direction * DistanceToSurface);
    }

    /// <summary>Nothing is sheltered by itself or by the ship that it is on.</summary>
    private bool IsSheltered(WorldEntity thing, WorldPosition outside) =>
        physics.FindObstacle(outside, Ballistics.MiddleOf(thing), (thing.Anchor ?? thing).Id) is not null;

    /// <summary>To its outside. The middle of a ship says little about how far its hull is.</summary>
    private static float DistanceTo(WorldEntity thing, Strike strike) => thing switch
    {
        _ when thing == strike.Target => 0,
        ShipEntity => float.PositiveInfinity,
        ShipPartEntity part => MathF.Max(0, (part.Middle - strike.Place).Length() - (part.Space.Size.Length() / 2)),
        _ => (Ballistics.MiddleOf(thing) - strike.Place).Length(),
    };

    private static int Share(int most, float distance, float reach) => distance < reach ? (int)(most * (1 - (distance / reach))) : 0;
}
