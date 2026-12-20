using System.Numerics;

namespace WorldsAdrift.Domain.World.Creatures;

/// <summary>How a creature gets from one place to another through the air.</summary>
/// <param name="agility">How fast it can change its speed or direction, in metres per second, every second.</param>
public sealed class Flight(float agility)
{
    private const float ArrivalDistance = 3;

    /// <summary>In radians, when it turns as sharply as it can.</summary>
    private const float SteepestBank = 0.9f;

    /// <summary>The part of a turn of its body that it makes every second.</summary>
    private const float TurnsPerSecond = 4;

    /// <summary>A creature that circles around a place without ever getting there goes somewhere else.</summary>
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(15);

    private TimeSpan _underWay = Patience;

    public WorldPosition Goal { get; private set; }

    /// <summary>In metres per second.</summary>
    public Vector3 Velocity { get; private set; }

    public void GoTo(WorldPosition goal)
    {
        Goal = goal;
        _underWay = TimeSpan.Zero;
    }

    public bool IsOver(WorldPosition position) => _underWay >= Patience || (Goal - position).Length() < ArrivalDistance;

    /// <summary>Lets time pass, and returns where that brings the creature.</summary>
    public LocalPlace Advance(LocalPlace from, Vector3 goal, float speed, TimeSpan elapsed)
    {
        _underWay += elapsed;
        var seconds = (float)elapsed.TotalSeconds;
        Vector3 wish = goal == Vector3.Zero ? Vector3.Zero : Vector3.Normalize(goal) * speed;
        Vector3 change = wish - Velocity;
        float largestChange = agility * seconds;
        Velocity += change.Length() > largestChange ? Vector3.Normalize(change) * largestChange : change;
        return new LocalPlace(
            from.Position + (Velocity * seconds),
            Velocity == Vector3.Zero
                ? from.Rotation
                : Quaternion.Slerp(from.Rotation, Along(Velocity, wish / speed), MathF.Min(1, TurnsPerSecond * seconds)));
    }

    /// <summary>With the nose forward, and leaning into the turn.</summary>
    private static Quaternion Along(Vector3 velocity, Vector3 wish)
    {
        Vector3 nose = Vector3.Normalize(velocity);
        float turnToTheRight = (wish.X * nose.Z) - (wish.Z * nose.X);
        return Quaternion.CreateFromYawPitchRoll(
            MathF.Atan2(nose.X, nose.Z), -MathF.Asin(Math.Clamp(nose.Y, -1, 1)), -turnToTheRight * SteepestBank);
    }
}
