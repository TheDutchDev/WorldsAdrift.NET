using System.Numerics;

namespace WorldsAdrift.Domain.World.Ships.Flight;

/// <summary>What the pilot wants the ship to do.</summary>
/// <param name="Axes">Pitch, yaw and roll, each from -1 to 1.</param>
/// <param name="Vertical">Up is positive, from -1 to 1.</param>
/// <param name="Throttle">Forward is positive, from -1 to 1.</param>
public sealed record Steering(Vector3 Axes, float Vertical, float Throttle)
{
    public static Steering Neutral { get; } = new(Vector3.Zero, Vertical: 0, Throttle: 0);

    /// <summary>The levers stay as they are when the pilot leaves, except the one for going up and down.</summary>
    public Steering WithoutPilot => this with { Vertical = 0 };
}
