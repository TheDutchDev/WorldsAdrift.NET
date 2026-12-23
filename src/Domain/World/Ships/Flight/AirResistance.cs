using System.Numerics;

namespace WorldsAdrift.Domain.World.Ships.Flight;

internal static class AirResistance
{
    private const float Coefficient = 0.007f;
    private const float Exponent = 2.5f;

    /// <summary>Stops a ship that has almost stopped, in metres per second every second.</summary>
    private const float Least = 0.03f;

    /// <summary>How the air changes the speed every second. Never so much that the ship would go back.</summary>
    /// <param name="velocity">How fast the ship goes through the air, in metres per second.</param>
    /// <param name="seconds">How much time has passed.</param>
    public static Vector3 SlowDown(Vector3 velocity, float seconds)
    {
        float speed = velocity.Length();
        return speed > 0
            ? velocity / speed * -MathF.Min((MathF.Pow(speed, Exponent) * Coefficient) + Least, speed / seconds)
            : Vector3.Zero;
    }
}
