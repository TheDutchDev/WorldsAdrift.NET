using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

public sealed class EngineEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    /// <summary>
    /// In newton. With this an ordinary ship goes as fast as in the original, where players measured a speed in knots of
    /// 50 times the root of twice its power divided by its weight.
    /// </summary>
    private const float ForcePerPower = 32;
    private const float LowestStat = 5;
    private const float HighestStat = 200;

    /// <summary>What the fuel efficiency is divided into, for the fuel per second. Players measured this too.</summary>
    private const float FuelNeed = 1.2f;

    /// <summary>What a boost adds at best: twice the thrust of the strongest engine.</summary>
    private const float LargestBoost = 2 * HighestStat * ForcePerPower;

    /// <summary>How many times as fast the best engine follows the throttle during a boost.</summary>
    private const float LargestAgility = 15;
    private const float SecondsToFullSpeed = 30;
    private const float SecondsToFullReverse = 40;
    private const float SecondsToStop = 1;

    /// <summary>How fast the propeller turns, from -1 to 1.</summary>
    public float Spin { get; private set; }

    /// <summary>In newton, at full speed.</summary>
    public float Power => Part.Stat("power") * ForcePerPower;

    /// <summary>In newton, what moonshine adds at full speed. At least as much as the weakest engine has.</summary>
    public float BoostPower => float.Lerp(LowestStat * ForcePerPower, LargestBoost, BoostQuality);

    /// <summary>The fuel it uses every second at full speed.</summary>
    public float Consumption => FuelNeed / MathF.Max(Part.Stat("fuelEfficiency"), LowestStat);

    public EngineHeat Heat { get; } = new(part.Stat("power"), part.Stat("overheatLimit"), part.Cooling);

    public Vector3 Force => Vector3.Transform(Vector3.UnitZ, Rotation) * (Power + (IsBoosted ? BoostPower : 0)) * Spin;

    private bool IsBoosted => Attachment is { Ship.Boost.IsActive: true };

    private float BoostQuality => Math.Clamp((Part.Stat("boost") - LowestStat) / (HighestStat - LowestStat), 0, 1);

    /// <summary>It takes time to follow the throttle, except when it is closed. An overheated engine does not follow it at all.</summary>
    public void Advance(float throttle, float seconds)
    {
        throttle = Heat.IsOverheated ? 0 : throttle;
        float agility = IsBoosted ? float.Lerp(1, LargestAgility, BoostQuality) : 1;
        float step = seconds * agility / throttle switch
        {
            > 0 => SecondsToFullSpeed,
            < 0 => SecondsToFullReverse,
            _ => SecondsToStop,
        };
        Spin += Math.Clamp(throttle - Spin, -step, step);
    }
}
