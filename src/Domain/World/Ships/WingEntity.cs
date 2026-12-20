using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Turns a ship that is moving, and slows it down when the throttle asks for the other direction.</summary>
public sealed class WingEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    /// <summary>The original value was never part of the client.</summary>
    private const float ForcePerStat = 5;
    private const float SpeedForFullPower = 10;

    /// <summary>What a wing does that is mounted the wrong way around, and the right way around.</summary>
    private static readonly Vector3 LeastEffect = new(0, 0, 8);
    private static readonly Vector3 MostEffect = new(13, 10, 13);

    public float Power => Part.Stat("power") * ForcePerStat;

    public float AirBrake => Part.Stat("airBrake") * ForcePerStat;

    /// <summary>In newton metre, seen from the ship.</summary>
    public Vector3 TorqueFor(Steering steering, Vector3 velocity)
    {
        Vector3 span = Vector3.Abs(Vector3.Transform(Vector3.UnitY, PlaceOnShip.Rotation));
        float power = Power * MathF.Min(velocity.Length() / SpeedForFullPower, 1);
        return ShipFlight.AxesOf(steering) * power * Vector3.Lerp(LeastEffect, MostEffect, span);
    }

    /// <summary>In newton, seen from the world.</summary>
    public Vector3 BrakingFor(Steering steering, Vector3 velocity)
    {
        Vector3 forward = Vector3.Transform(Vector3.UnitZ, Attachment!.Ship.Rotation);
        return Vector3.Dot(forward * steering.Throttle, velocity) < 0 ? velocity * -AirBrake : Vector3.Zero;
    }
}
