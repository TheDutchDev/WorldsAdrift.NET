using System.Numerics;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Domain.World.Ships.Flight;

/// <summary>How a ship flies. The formulas and numbers are those of the original game.</summary>
internal sealed class ShipFlight(Random random)
{
    private const float Righting = 2;

    /// <summary>Every ship turns a little without wings. Heavy ships have proportionally less of it.</summary>
    private static readonly Vector3 TurningPower = new(0.002f, 0.01f, 0.002f);
    private const float TurningPowerPerMass = 1.75f;

    /// <summary>How fast a ship goes to its berth, in metres per second. The last part goes slower.</summary>
    private const float GlidingSpeed = 3;
    private const float SpeedPerDistance = 0.5f;

    /// <summary>How eagerly it takes that speed. With these values it stops without going back and forth.</summary>
    private const float Eagerness = 2;

    /// <summary>How much less the wind of a wall does to a heavy ship, and the weight in kilograms from which that is so.</summary>
    private const float ShelterOfWeight = 0.75f;
    private const float HeavyWeight = 4000;

    private readonly Buoyancy _buoyancy = new();
    private readonly Turbulence _turbulence = new(random);

    public Push Fly(ShipEntity ship, BodyMotion motion, Air air, float seconds)
    {
        float mass = ship.Mass;
        Steering steering = ship.Steering;
        ShipForces forces = new(motion.Rotation, ship.Centre);
        forces.Add(new Vector3(0, _buoyancy.Advance(steering.Vertical, motion.Velocity.Y, mass, ship.Lift, seconds), 0));
        Vector3 stream = air.Stream * (1 - (ShelterOfWeight * MathF.Min(mass / HeavyWeight, 1)));
        forces.Add(AirResistance.SlowDown(motion.Velocity - stream, seconds) * mass);
        _turbulence.Shake(forces, motion.Rotation, air.Squall, seconds);
        forces.Turn(AxesOf(steering) * TurningPower * MathF.Pow(mass, TurningPowerPerMass));
        KeepUpright(forces, motion.Rotation, mass);
        RunEngines(ship, forces, seconds);
        foreach (WingEntity wing in ship.Parts.OfType<WingEntity>().Where(wing => wing.Condition.IsWorking))
        {
            forces.Turn(wing.TorqueFor(steering, motion.Velocity));
            forces.AddAt(wing.BrakingFor(steering, motion.Velocity), wing.PlaceOnShip.Position);
        }

        foreach (SailEntity sail in ship.Parts.OfType<SailEntity>().Where(sail => sail.Condition.IsWorking))
        {
            forces.AddAt(sail.ForceIn(air.Wind, motion.Rotation), sail.PlaceOnShip.Position);
        }

        return forces.Total;
    }

    /// <summary>Moves a ship that is left alone to its berth.</summary>
    public Push Glide(ShipEntity ship, BodyMotion motion, WorldPosition berth)
    {
        float mass = ship.Mass;
        ShipForces forces = new(motion.Rotation, ship.Centre);
        Vector3 wanted = (berth - motion.Position) * SpeedPerDistance;
        wanted *= GlidingSpeed / MathF.Max(wanted.Length(), GlidingSpeed);
        forces.Add((wanted - motion.Velocity) * Eagerness * mass);
        forces.Add(new Vector3(0, mass * Earth.Gravity, 0));
        KeepUpright(forces, motion.Rotation, mass);
        return forces.Total;
    }

    /// <summary>Rolling to the right is a negative rotation.</summary>
    internal static Vector3 AxesOf(Steering steering) => steering.Axes with { Z = -steering.Axes.Z };

    private static void KeepUpright(ShipForces forces, Quaternion rotation, float mass)
    {
        Vector3 up = Vector3.Transform(Vector3.UnitY, rotation);
        Vector3 torque = 2 * Vector3.Cross(up with { Y = 0 }, new Vector3(0, Righting * mass, 0));
        forces.Turn(Vector3.Transform(torque, Quaternion.Inverse(rotation)));
    }

    private static void RunEngines(ShipEntity ship, ShipForces forces, float seconds)
    {
        foreach (EngineEntity engine in ship.Parts.OfType<EngineEntity>())
        {
            engine.Advance(ship.Fuel > 0 && engine.Condition.IsWorking ? ship.Steering.Throttle : 0, seconds);
            ship.BurnFuel(engine.Consumption * MathF.Abs(engine.Spin) * seconds);
            forces.AddAt(engine.Force, engine.PlaceOnShip.Position);
        }
    }
}
