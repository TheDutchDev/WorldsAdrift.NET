using System.Numerics;

namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>One shot with a projectile that takes time to arrive.</summary>
/// <param name="Source">What fired it.</param>
/// <param name="Shooter">Who fired it, or null when nobody did.</param>
/// <param name="Velocity">In metres per second.</param>
/// <param name="DamageToPlayers">In points of health, for someone right where it explodes.</param>
/// <param name="DamageToOthers">The same for ships and other things.</param>
public sealed record Shot(
    WorldEntity Source,
    PlayerEntity? Shooter,
    WorldPosition Muzzle,
    Vector3 Velocity,
    DateTimeOffset Moment,
    int DamageToPlayers,
    int DamageToOthers);
