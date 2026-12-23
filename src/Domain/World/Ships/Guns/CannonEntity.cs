using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Domain.World.Ships.Guns;

/// <summary>
/// Fires shells that explode. The numbers are guesses: only what the qualities of a cannon are called is known, and that it
/// harms ships more than players.
/// </summary>
public sealed class CannonEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : GunEntity(id, part, position, rotation)
{
    public const float BarrelLength = 1.6f;

    private const int DamageToPlayers = 70;

    /// <summary>How many times as much damage to players the shards of a shell do, for the lowest and the highest quality.</summary>
    private const float LeastFragmentation = 0.1f;
    private const float MostFragmentation = 2.5f;

    /// <summary>Players needed 12 to 15 shells for a large panel, depending on the metal.</summary>
    private const int DamageToOthers = 140;

    /// <summary>Where the barrel turns, seen from the cannon.</summary>
    public static Vector3 Pivot { get; } = new(0, 0.9f, 0);

    public override string Ammunition => "cannonShell";

    public override TimeSpan Cooldown => TimeSpan.FromSeconds(FromStat("rateOfFire", 6, 1.5f));

    /// <summary>In metres per second.</summary>
    public float MuzzleSpeed => FromStat("range", 60, 200);

    /// <summary>A cannon from before this was a quality does the usual damage.</summary>
    private float Fragmentation => Part.FindStat("frag") is null ? 1 : FromStat("frag", LeastFragmentation, MostFragmentation);

    public Shot Shoot(DateTimeOffset moment)
    {
        Vector3 direction = Vector3.Transform(Aim.Direction, Rotation);
        return new Shot(
            Source: this,
            Gunner,
            Position + Vector3.Transform(Pivot, Rotation) + (direction * BarrelLength),
            direction * MuzzleSpeed,
            moment,
            (int)(DamageToPlayers * Fragmentation),
            DamageToOthers);
    }
}
