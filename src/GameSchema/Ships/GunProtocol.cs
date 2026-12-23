using System.Numerics;
using Bossa.Travellers.Controls;
using Bossa.Travellers.Items;
using Bossa.Travellers.Motion;
using Bossa.Travellers.Physical;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class GunProtocol : IGunProtocol
{
    private const float SecondsToFade = 12;

    /// <summary>The game's own highest: a hit on the head.</summary>
    private const float HighestMultiplier = 4;

    public static TurretState.Data AimOf(GunEntity gun) => new(
        gun.Aim.Yaw, gun.Aim.Pitch, hasPilot: gun.Gunner is not null, gun.WidestYaw is { } widest ? new Option<float>(widest) : new Option<float>());

    public static TemperatureState.Data TemperatureOf(GunEntity gun) => new(gun.Heat.Temperature, coolingFactor: 1);

    public static OverheatingShipPartState.Data OverheatingOf(GunEntity gun) => new(
        canSupercool: false, BarrelHeat.Overheated, BarrelHeat.CoolEnough, isSupercooling: false, gun.Heat.IsOverheated);

    public static ProjectileShooterState.Data StateOf(CannonEntity cannon) => new(
        ProjectileType.CannonShell.Prefab,
        cannon.Id.ToGame(),
        (float)cannon.Cooldown.TotalSeconds,
        lastShot: 0,
        new Vector3d(CannonEntity.Pivot.X, CannonEntity.Pivot.Y, CannonEntity.Pivot.Z),
        CannonEntity.BarrelLength,
        cannon.MuzzleSpeed,
        ShooterSource.Player,
        SecondsToFade,
        projectileDamagePlayer: 0,
        projectileDamageOthers: 0,
        cannon.HeatPerShot);

    public static SwivelGunState.Data StateOf(SwivelGunEntity gun) => new(
        gun.Range, gun.Spread, SwivelGunEntity.DamagePerPellet, (float)gun.Cooldown.TotalSeconds, gun.HeatPerShot);

    public static ProjectileState.Data StateOf(ProjectileEntity projectile)
    {
        Shot shot = projectile.Shot;
        return new ProjectileState.Data(
            projectile.Type.Prefab,
            shot.Source.Id.ToGame(),
            shot.Velocity.Length(),
            Vector3.Normalize(shot.Velocity).ToGame(),
            shot.Muzzle.ToCoordinates(),
            shot.Velocity.ToGame(),
            autoPosition: false,
            shot.Moment.ToUnixTimeMilliseconds(),
            projectile.IsSpent,
            SourceOf(shot),
            projectile.Type.Falls,
            shot.DamageToPlayers,
            shot.DamageToOthers);
    }

    public static ExplodableState.Data ExplosiveOf(ProjectileEntity projectile) => new(
        projectile.IsSpent,
        projectile.Shot.DamageToOthers,
        (projectile.Shot.Shooter ?? projectile.Shot.Source).Id.ToGame(),
        projectile.Shot.DamageToPlayers,
        SourceOf(projectile.Shot));

    public static ExplodableState.Data ExplosiveOf(BombEntity bomb) => new(
        bomb.IsSpent,
        bomb.Blast.DamageToOthers,
        (bomb.Blast.Cause ?? bomb.Mount.Parent).Id.ToGame(),
        bomb.Blast.DamageToPlayers,
        ShooterSource.Player);

    public GunnerInput ReadInput(ComponentPayload update)
    {
        var input = (TurretControlInput.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return new GunnerInput(input.lookAt.HasValue ? input.lookAt.Value.ToPosition() : null, input.shoot.Count > 0);
    }

    public IReadOnlyList<PelletShot> ReadPellets(ComponentPayload update)
    {
        var shots = (MountedGunShotState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. shots.shotFired.Select(shot => new PelletShot(
                shot.weaponEntId.ToDomain(),
                [.. shot.shotInfo.pelletInfos.Where(pellet => pellet.applyDamage && pellet.hitEntity.HasValue).Select(ImpactOf)])),
        ];
    }

    public ComponentPayload DescribeGunner(GunEntity? gun)
    {
        Improbable.EntityId id = gun?.Id.ToGame() ?? NoEntity.Id;
        PilotState.Update update = new PilotState.Update()
            .SetDrivingEntityId(id)
            .SetControlEntityId(id)
            .SetControlType(gun is null ? ControlVehicleType.None : ControlVehicleType.Turret);
        return Payload.Of(gun is null ? update.AddStopPiloting(default) : update.AddStartPiloting(default));
    }

    public ComponentPayload DescribeAim(GunEntity gun) => Payload.Of(AimOf(gun).ToUpdate());

    public IReadOnlyList<ComponentPayload> DescribeHeat(GunEntity gun) =>
        [Payload.Of(TemperatureOf(gun).ToUpdate()), Payload.Of(OverheatingOf(gun).ToUpdate())];

    public ComponentPayload DescribeShot(CannonEntity cannon, DateTimeOffset moment) => Payload.Of(
        new ProjectileShooterState.Update().SetLastShot(moment.ToUnixTimeMilliseconds()).AddShoot(default));

    public IReadOnlyList<ComponentPayload> DescribeExplosion(IExplosive explosive, Strike strike)
    {
        RelativeLocation place = PlaceOf(strike);
        ComponentPayload explosion = Payload.Of(new ExplodableState.Update().SetHasExploded(true).AddExplode(new Explode(place)));
        return explosive is ProjectileEntity
            ? [Payload.Of(new ProjectileState.Update().SetDestroyed(true).AddProjectileHit(new ProjectileHit(place))), explosion]
            : [explosion];
    }

    private static ShooterSource SourceOf(Shot shot) => shot.Shooter is null ? ShooterSource.IslandTurret : ShooterSource.Player;

    private static BulletImpact ImpactOf(PelletInfo pellet) => new(
        pellet.hitEntity.Value.ToDomain(), new LocalPlace(Vector3.Zero, Quaternion.Identity), Math.Clamp(pellet.damageMultiplier, 0, HighestMultiplier));

    private static RelativeLocation PlaceOf(Strike strike)
    {
        Quaternion back = Quaternion.Inverse(strike.Target.Rotation);
        return new RelativeLocation(
            strike.Target.Id.ToGame(),
            Vector3.Transform(strike.Place - strike.Target.Position, back).ToGame(),
            back.ToGame());
    }
}
