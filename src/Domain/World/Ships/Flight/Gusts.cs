using System.Numerics;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Domain.World.Ships.Flight;

/// <summary>The gusts of one kind that hit a ship, one after the other.</summary>
internal sealed class Gusts(Random random)
{
    /// <summary>In seconds.</summary>
    private const float Duration = 0.5f;

    private float _untilNext;
    private float _age = Duration;
    private Vector3 _force;

    /// <summary>Returns how it pushes, in newton.</summary>
    /// <param name="gust">What they are like.</param>
    /// <param name="squall">Where the ship is.</param>
    /// <param name="seconds">How much time has passed.</param>
    public Vector3 Blow(Gust gust, Squall squall, float seconds)
    {
        _age += seconds;
        _untilNext -= seconds;
        if (_untilNext <= 0)
        {
            _untilNext = random.Between(gust.ShortestPause, gust.LongestPause);
            _force = DirectionIn(squall.Wall.Kind) * gust.Strength * squall.Intensity / Duration;
            _age = 0;
        }

        return _force * SwellAt(_age / Duration);
    }

    /// <summary>A gust grows until it is halfway, and fades after that. On average, it is 1.</summary>
    private static float SwellAt(float progress) => 2 * MathF.Max(0, 1 - MathF.Abs((2 * progress) - 1));

    private Vector3 DirectionIn(WallKind wall)
    {
        (float x, float z) = MathF.SinCos(random.NextSingle() * MathF.Tau);
        return wall == WallKind.WindRift ? -Vector3.UnitY : new Vector3(x, 0, z);
    }
}
