using System.Numerics;

namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>Flies in the same path as the client calculates, so that both agree on what it hits.</summary>
public sealed class ProjectileEntity(EntityId id, ProjectileType type, Shot shot)
    : WorldEntity(id, new Prefab(type.Prefab), shot.Muzzle, RotationAlong(shot.Velocity)), IExplosive
{
    public const float Radius = 0.5f;

    private static readonly TimeSpan LongestFlight = TimeSpan.FromSeconds(12);
    private static readonly Vector3 Gravity = new(0, -9.81f, 0);

    public ProjectileType Type { get; } = type;

    public Shot Shot { get; } = shot;

    public Blast Blast => new(Shot.Shooter, Shot.DamageToPlayers, Shot.DamageToOthers, Type.ReachToPlayers, Type.ReachToOthers);

    public bool IsSpent { get; private set; }

    public override float ViewDistance => 1500;

    /// <summary>What it cannot hit, because it comes from there.</summary>
    public WorldEntity Origin => Shot.Source.Anchor ?? Shot.Source;

    public WorldPosition PositionAt(DateTimeOffset moment)
    {
        float seconds = MathF.Max(0, (float)(moment - Shot.Moment).TotalSeconds);
        Vector3 fall = Type.Falls ? Gravity / 2 * seconds * seconds : Vector3.Zero;
        return Shot.Muzzle + (Shot.Velocity * seconds) + fall;
    }

    public bool IsLostAt(DateTimeOffset moment) => moment - Shot.Moment > LongestFlight;

    public void Explode() => IsSpent = true;

    private static Quaternion RotationAlong(Vector3 velocity) =>
        Quaternion.CreateFromYawPitchRoll(
            MathF.Atan2(velocity.X, velocity.Z),
            -MathF.Atan2(velocity.Y, new Vector2(velocity.X, velocity.Z).Length()),
            0);
}
