using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class FireTurret(WorldStage stage, TimeProvider clock) : IEventHandler<TurretShotDue>
{
    public void Handle(TurretShotDue @event)
    {
        TurretEntity turret = @event.Turret;
        if (turret.Mood != TurretMood.Broken)
        {
            Shot shot = new(
                Source: turret,
                Shooter: null,
                turret.Muzzle,
                turret.DirectionOfShot(@event.Index) * turret.Type.ProjectileSpeed,
                clock.GetUtcNow(),
                turret.Type.Damage,
                turret.Type.Damage);
            stage.Add(id => new ProjectileEntity(id, turret.Type.Projectile, shot));
        }
    }
}
