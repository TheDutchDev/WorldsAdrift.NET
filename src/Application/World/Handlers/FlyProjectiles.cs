using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Clients calculate the path of a projectile by themselves, so they only need to know where it ends.</summary>
public sealed class FlyProjectiles(GameWorld world, WorldStage stage, Ballistics ballistics, Explosives explosives)
    : IEventHandler<PhysicsDue>
{
    public void Handle(PhysicsDue @event)
    {
        foreach (ProjectileEntity projectile in world.Entities.OfType<ProjectileEntity>().Where(projectile => !projectile.IsSpent).ToArray())
        {
            Fly(projectile, @event);
        }
    }

    private void Fly(ProjectileEntity projectile, PhysicsDue @event)
    {
        FlightPath path = new(projectile.Position, projectile.PositionAt(@event.Moment));
        if (ballistics.FindStrike(projectile, path) is { } strike)
        {
            explosives.Explode(projectile, strike);
        }
        else if (projectile.IsLostAt(@event.Moment))
        {
            stage.Remove(projectile);
        }
        else
        {
            projectile.MoveTo(path.To, projectile.Rotation, @event.Elapsed);
        }
    }
}
