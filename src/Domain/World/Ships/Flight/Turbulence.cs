using System.Numerics;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Domain.World.Ships.Flight;

/// <summary>The gusts and the twisting inside of a weather wall. It behaves like that of the original game.</summary>
internal sealed class Turbulence(Random random)
{
    private readonly Gusts _small = new(random);
    private readonly Gusts _big = new(random);
    private float _untilPhase;
    private float _wantedTwist;
    private float _twist;

    public void Shake(ShipForces forces, Quaternion rotation, Squall? squall, float seconds)
    {
        if (squall is null)
        {
            _wantedTwist = _twist = _untilPhase = 0;
            return;
        }

        WallForce force = squall.Wall.Force;
        forces.Add(_small.Blow(force.Small, squall, seconds) + _big.Blow(force.Big, squall, seconds));
        if (force.Twist is { } twist)
        {
            forces.Turn(Vector3.Transform(TurnTo(squall, twist, rotation, seconds), Quaternion.Inverse(rotation)));
        }
    }

    private Vector3 TurnTo(Squall squall, Twist twist, Quaternion rotation, float seconds)
    {
        _untilPhase -= seconds;
        if (_untilPhase <= 0)
        {
            _wantedTwist = random.Between(twist.Least, twist.Most);
            _untilPhase = random.Between(twist.ShortestPhase, twist.LongestPhase);
        }

        _twist += (_wantedTwist - _twist) * MathF.Min(1, Twist.Eagerness * seconds);
        Vector3 forward = Vector3.Transform(Vector3.UnitZ, rotation) with { Y = 0 };
        if (forward == Vector3.Zero)
        {
            return Vector3.Zero;
        }

        forward = Vector3.Normalize(forward);
        Vector3 wall = squall.Wall.Direction;
        float side = Vector3.Cross(forward, wall).Y < 0 ? -1 : 1;
        return Vector3.UnitY * side * _twist * squall.Intensity * Twist.Easing(Vector3.Dot(forward, wall));
    }
}
