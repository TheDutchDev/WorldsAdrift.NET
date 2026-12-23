using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships.Guns;

/// <summary>Fires a cloud of pellets at players. The client of the gunner calculates what they hit. The numbers are guesses.</summary>
public sealed class SwivelGunEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : GunEntity(id, part, position, rotation)
{
    public const int PelletsPerShot = 32;
    public const int DamagePerPellet = 4;

    public override string Ammunition => "swivelGunShell";

    public override TimeSpan Cooldown => TimeSpan.FromSeconds(FromStat("rateOfFire", 3, 0.6f));

    /// <summary>In metres.</summary>
    public float Range => FromStat("range", 30, 130);

    /// <summary>How far pellets stray from the middle, in degrees.</summary>
    public float Spread => FromStat("choke", 8, 1);
}
