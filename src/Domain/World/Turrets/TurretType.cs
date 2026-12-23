using System.Numerics;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Domain.World.Turrets;

/// <summary>What all turrets of one kind have in common. Distances are in metres, times in seconds.</summary>
/// <param name="Prefab">What it looks like.</param>
/// <param name="KiokiPrefab">What it looks like on an island of the Kioki, or null when that makes no difference.</param>
/// <param name="LowestTier">The tier of the regions where it begins to appear.</param>
/// <param name="HighestTier">The tier of the regions where it appears for the last time.</param>
/// <param name="Resilience">How much damage it can take.</param>
/// <param name="SeenRange">How close players can come before it notices them.</param>
/// <param name="LostRange">How far they have to go before it loses them.</param>
/// <param name="TimeToDeploy">How long it takes to wake up.</param>
/// <param name="TimeBetweenShots">How long it takes to load.</param>
/// <param name="TimeToGuess">How long it keeps shooting at where it saw somebody last.</param>
/// <param name="TimeToClose">How long it stays awake after that.</param>
/// <param name="Agility">Which part of the way to its target it turns, every second. More than 1 is possible.</param>
/// <param name="Projectiles">How many projectiles it fires at a time.</param>
/// <param name="Spread">How far the second and third projectile go to the side, in degrees.</param>
/// <param name="ProjectileDelay">The time between projectiles of one shot.</param>
/// <param name="Projectile">What it fires.</param>
/// <param name="ProjectileSpeed">In metres per second.</param>
/// <param name="Damage">In points of health.</param>
/// <param name="Pivot">Where the barrel turns, seen from the turret.</param>
/// <param name="BarrelLength">From there to the muzzle.</param>
/// <param name="Joints">In the order of the game's model.</param>
public sealed record TurretType(
    string Prefab,
    string? KiokiPrefab,
    int LowestTier,
    int HighestTier,
    int Resilience,
    float SeenRange,
    float LostRange,
    double TimeToDeploy,
    double TimeBetweenShots,
    double TimeToGuess,
    double TimeToClose,
    float Agility,
    int Projectiles,
    float Spread,
    double ProjectileDelay,
    ProjectileType Projectile,
    float ProjectileSpeed,
    int Damage,
    Vector3 Pivot,
    float BarrelLength,
    IReadOnlyList<TurretJoint> Joints)
{
    public bool LooksLike(string prefab) => prefab == Prefab || prefab == KiokiPrefab;
}
