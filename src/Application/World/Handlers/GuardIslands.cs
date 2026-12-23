using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets turrets look for players and shoot at them.</summary>
public sealed class GuardIslands(
    GameWorld world, WorldSessions sessions, WorldStage stage, IPhysicsEngine physics, ITurretProtocol protocol, IWorldEventQueue queue)
    : IEventHandler<PhysicsDue>
{
    public void Handle(PhysicsDue @event)
    {
        foreach (TurretEntity turret in world.Entities.OfType<TurretEntity>().Where(turret => turret.Mood != TurretMood.Broken).ToArray())
        {
            (TurretMood mood, Aim aim) = (turret.Mood, turret.Aim);
            bool fires = turret.Watch(TargetOf(turret), @event.Elapsed);
            if (turret.Mood != mood)
            {
                stage.Update(turret, protocol.DescribeMood(turret));
            }
            else if (turret.Aim != aim)
            {
                stage.Update(turret, protocol.DescribeAim(turret));
            }

            if (fires)
            {
                Fire(turret);
            }
        }
    }

    private void Fire(TurretEntity turret)
    {
        stage.Update(turret, protocol.DescribeShot(turret));
        for (int i = 0; i < turret.Type.Projectiles; i++)
        {
            queue.EnqueueAfter(TimeSpan.FromSeconds(turret.Type.ProjectileDelay * i), new TurretShotDue(turret, i));
        }
    }

    /// <summary>Returns where the nearest player in sight is.</summary>
    private WorldPosition? TargetOf(TurretEntity turret) => sessions.All
        .Select(session => session.Player)
        .Where(player => player is { IsActive: true, Health.IsAlive: true })
        .Select(player => (WorldPosition?)Ballistics.MiddleOf(player))
        .Where(place => (place!.Value - turret.Pivot).Length() < turret.Range)
        .OrderBy(place => (place!.Value - turret.Pivot).Length())
        .FirstOrDefault(place => !physics.IsBlocked(turret.Pivot, place!.Value));
}
