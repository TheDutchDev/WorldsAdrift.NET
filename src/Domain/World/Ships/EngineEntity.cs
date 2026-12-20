using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

public sealed class EngineEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    /// <summary>In newton. The original value was never part of the client.</summary>
    private const float ForcePerPower = 100;
    private const float LargestConsumption = 0.25f;
    private const float SecondsToFullSpeed = 30;
    private const float SecondsToFullReverse = 40;
    private const float SecondsToStop = 1;

    /// <summary>How fast the propeller turns, from -1 to 1.</summary>
    public float Spin { get; private set; }

    /// <summary>In newton, at full speed.</summary>
    public float Power => Part.Stat("power") * ForcePerPower;

    /// <summary>The fuel it uses every second at full speed.</summary>
    public float Consumption => LargestConsumption * (1 - (Part.Stat("fuelEfficiency") / 100f));

    public Vector3 Force => Vector3.Transform(Vector3.UnitZ, Rotation) * Power * Spin;

    /// <summary>It takes time to follow the throttle, except when it is closed.</summary>
    public void Advance(float throttle, float seconds)
    {
        float step = seconds / throttle switch
        {
            > 0 => SecondsToFullSpeed,
            < 0 => SecondsToFullReverse,
            _ => SecondsToStop,
        };
        Spin += Math.Clamp(throttle - Spin, -step, step);
    }
}
