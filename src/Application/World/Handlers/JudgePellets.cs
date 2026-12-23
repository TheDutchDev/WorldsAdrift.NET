using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client tells what the pellets of its swivel gun hit. This checks whether that is possible.</summary>
public sealed class JudgePellets(
    WorldSessions sessions, IGunProtocol protocol, Gunsmith gunsmith, Explosives explosives, IEventBus events, TimeProvider clock)
    : PlayerRequestHandler(PlayerComponents.Pellets, sessions)
{
    /// <summary>In metres. Both can move while the message is under way.</summary>
    private const float Tolerance = 10;

    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (PelletShot shot in protocol.ReadPellets(update))
        {
            if (session.Player.Using is SwivelGunEntity gun
                && gun.Id == shot.Gun
                && gun.Gunner == session.Player
                && gunsmith.TryFire(gun, clock.GetUtcNow()))
            {
                Judge(session, gun, shot);
            }
        }
    }

    private void Judge(PlayerSession session, SwivelGunEntity gun, PelletShot shot)
    {
        foreach (IGrouping<EntityId, BulletImpact> hits in shot.Hits.Take(SwivelGunEntity.PelletsPerShot).GroupBy(hit => hit.Target))
        {
            if (session.FindEntity(hits.Key) is { } target && (target.Position - gun.Position).Length() < gun.Range + Tolerance)
            {
                Hit(session, target, hits.First(), (int)hits.Sum(hit => SwivelGunEntity.DamagePerPellet * hit.DamageMultiplier));
            }
        }
    }

    /// <summary>A pellet can stop a shell in the air.</summary>
    private void Hit(PlayerSession session, WorldEntity target, BulletImpact impact, int damage)
    {
        if (target is ProjectileEntity projectile)
        {
            explosives.Explode(projectile, new Strike(projectile, projectile.Position));
        }
        else
        {
            events.Publish(new BulletHit(session, target, impact, damage));
        }
    }
}
