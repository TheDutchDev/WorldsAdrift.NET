using System.Numerics;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTurretCatalog : ITurretCatalog
{
    public static TurretType Light { get; } = new(
        "LightTurret",
        KiokiPrefab: null,
        LowestTier: 1,
        HighestTier: 4,
        Resilience: 100,
        SeenRange: 30,
        LostRange: 50,
        TimeToDeploy: 0.6,
        TimeBetweenShots: 2,
        TimeToGuess: 6,
        TimeToClose: 8,
        Agility: 15,
        Projectiles: 3,
        Spread: 1.5f,
        ProjectileDelay: 0,
        new ProjectileType("LightProjectile", Falls: false, ReachToPlayers: 2, ReachToOthers: 1),
        ProjectileSpeed: 40,
        Damage: 15,
        Pivot: new Vector3(0, 1.5f, 0),
        BarrelLength: 1,
        Joints: []);

    public IReadOnlyList<TurretType> All { get; } = [Light];
}
