using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ShootTurret(DamageControl damage) : IEventHandler<BulletHit>
{
    public void Handle(BulletHit @event)
    {
        if (@event.Target is TurretEntity turret)
        {
            damage.Harm(turret, @event.Damage);
        }
    }
}
