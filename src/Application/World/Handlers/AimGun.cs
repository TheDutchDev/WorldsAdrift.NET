using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Turns a gun to where its gunner looks, and fires cannons. The client itself reports the shots of a swivel gun.</summary>
public sealed class AimGun(WorldSessions sessions, WorldStage stage, IGunProtocol protocol, Gunsmith gunsmith, TimeProvider clock)
    : PlayerRequestHandler(PlayerComponents.Aiming, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (session.Player.Using is not GunEntity gun || gun.Gunner != session.Player)
        {
            return;
        }

        GunnerInput input = protocol.ReadInput(update);
        if (input.Target is { } target)
        {
            gun.AimAt(target);
            stage.Update(gun, protocol.DescribeAim(gun));
        }

        if (input.Fires && gun is CannonEntity cannon)
        {
            Fire(cannon, clock.GetUtcNow());
        }
    }

    private void Fire(CannonEntity cannon, DateTimeOffset moment)
    {
        if (gunsmith.TryFire(cannon, moment))
        {
            stage.Update(cannon, protocol.DescribeShot(cannon, moment));
            stage.Add(id => new ProjectileEntity(id, ProjectileType.CannonShell, cannon.Shoot(moment)));
        }
    }
}
