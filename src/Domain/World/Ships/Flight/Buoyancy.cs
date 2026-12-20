using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Ships.Flight;

/// <summary>The lift of the cores. It carries the ship, and moves it gently up and down.</summary>
internal sealed class Buoyancy
{
    /// <summary>In metres per second.</summary>
    private const float FastestClimb = 2;

    /// <summary>In metres per second, every second.</summary>
    private const float Acceleration = 1;
    private const float SecondsToRespond = 0.16f;

    private float _climb;
    private float _change;

    /// <param name="vertical">What the pilot wants, from -1 to 1.</param>
    /// <param name="speed">How fast the ship goes up.</param>
    /// <param name="mass">The weight of the ship in kilograms.</param>
    /// <param name="lift">What the cores can carry, in kilograms.</param>
    /// <param name="seconds">How much time has passed.</param>
    public float Advance(float vertical, float speed, float mass, float lift, float seconds)
    {
        bool isFastEnough = MathF.Abs(speed) > FastestClimb && MathF.Sign(speed) == MathF.Sign(vertical);
        Follow(isFastEnough ? 0 : vertical * Acceleration * mass, seconds);
        return Math.Clamp((mass * Earth.Gravity) + _climb, 0, lift * Earth.Gravity);
    }

    /// <summary>Goes to the target without a shock, like a spring that does not swing.</summary>
    private void Follow(float target, float seconds)
    {
        float pull = 2 / SecondsToRespond;
        float decay = MathF.Exp(-pull * seconds);
        float distance = _climb - target;
        float swing = (_change + (pull * distance)) * seconds;
        _change = (_change - (pull * swing)) * decay;
        _climb = target + ((distance + swing) * decay);
    }
}
