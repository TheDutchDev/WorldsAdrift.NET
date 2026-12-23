using Bossa.Travellers.Turrets;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.GameSchema;

internal sealed class TurretProtocol : ITurretProtocol
{
    public static IslandTurretCoreFSIMState.Data StateOf(TurretEntity turret) => new(
        StateFor(turret.Mood), AnimationFor(turret), RotationsOf(turret), turret.IsDeployed, turret.TargetDistance);

    public ComponentPayload DescribeMood(TurretEntity turret) => Payload.Of(StateOf(turret).ToUpdate());

    public ComponentPayload DescribeAim(TurretEntity turret) => Payload.Of(new IslandTurretCoreFSIMState.Update()
        .SetLocalRotations(RotationsOf(turret))
        .SetTargetDistance(turret.TargetDistance));

    /// <summary>The client only needs this for the flash. The projectiles have their own components.</summary>
    public ComponentPayload DescribeShot(TurretEntity turret) => Payload.Of(new ProjectileIslandTurretFSIMState.Update()
        .AddTurretShootEvent(new TurretShootAt(projectiles: [], (float)turret.Type.ProjectileDelay)));

    private static Improbable.Collections.List<Improbable.Corelibrary.Math.Quaternion32> RotationsOf(TurretEntity turret) =>
        [.. turret.Type.Joints.Select(joint => joint.RotationFor(turret.Aim).ToPacked())];

    private static IslandTurretAnimationState AnimationFor(TurretEntity turret) =>
        turret.IsDeployed ? IslandTurretAnimationState.Deploy : IslandTurretAnimationState.Undeploy;

    private static IslandTurretTargetingState StateFor(TurretMood mood) => mood switch
    {
        TurretMood.Waking => IslandTurretTargetingState.Deploying,
        TurretMood.Attacking => IslandTurretTargetingState.HasTarget,
        TurretMood.Guessing => IslandTurretTargetingState.GuessingTarget,
        TurretMood.Alert => IslandTurretTargetingState.NoTarget,
        TurretMood.Broken => IslandTurretTargetingState.Dead,
        _ => IslandTurretTargetingState.LookingForTarget,
    };
}
