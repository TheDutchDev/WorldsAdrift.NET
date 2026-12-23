using System.Numerics;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>Finds out what a projectile hits. The physics know the ground, ships and loose things; the rest is found by its size.</summary>
public sealed class Ballistics(GameWorld world, IPhysicsEngine physics)
{
    /// <summary>In metres.</summary>
    private const float PlayerSize = 0.7f;
    private const float CreatureSize = 1.5f;
    private const float TurretSize = 1.5f;

    /// <summary>From the feet of a player to the middle.</summary>
    public static Vector3 Waist { get; } = new(0, 1, 0);

    /// <summary>Returns the first thing in its way, or null when there is nothing.</summary>
    public Strike? FindStrike(ProjectileEntity projectile, FlightPath path)
    {
        Obstacle? obstacle = physics.FindObstacle(path.From, path.To, projectile.Origin.Id);
        FlightPath free = obstacle is null ? path : path with { To = obstacle.Place };
        WorldEntity? struck = world.Entities
            .Where(entity => SizeOf(entity) is { } size && IsTarget(entity, projectile) && free.ComesWithin(size + ProjectileEntity.Radius, MiddleOf(entity)))
            .MinBy(entity => free.ShareTo(MiddleOf(entity)));
        if (struck is not null)
        {
            return new Strike(struck, free.At(free.ShareTo(MiddleOf(struck))));
        }

        return obstacle is null
            ? null
            : new Strike(obstacle.Entity is { } id && world.Find(id) is { } entity ? entity : world.NearestIsland(obstacle.Place), obstacle.Place);
    }

    public static WorldPosition MiddleOf(WorldEntity entity) => entity switch
    {
        PlayerEntity => entity.Position + Waist,
        TurretEntity turret => turret.Pivot,
        ShipPartEntity part => part.Middle,
        _ => entity.Position,
    };

    private static bool IsTarget(WorldEntity entity, ProjectileEntity projectile) =>
        entity != projectile.Shot.Shooter && entity != projectile.Shot.Source && entity.Anchor != projectile.Origin;

    private static float? SizeOf(WorldEntity entity) => entity switch
    {
        PlayerEntity { Health.IsAlive: true } => PlayerSize,
        CreatureEntity { IsAlive: true } => CreatureSize,
        TurretEntity => TurretSize,
        ShipPartEntity { Attachment: not null } part => part.Space.Size.Length() / 2,
        _ => null,
    };
}
