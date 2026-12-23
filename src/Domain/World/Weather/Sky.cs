using System.Numerics;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Weather;

/// <summary>Everything in the air that stays where it is: the walls, and the wind that keeps ships inside the world.</summary>
public sealed class Sky(IWorldAtlas atlas)
{
    /// <summary>The highest place without a wind back down, in metres.</summary>
    private const float Ceiling = 800;

    /// <summary>The distance in metres over which the wind at the edge grows to its full strength.</summary>
    private const float EdgeWidth = 400;

    /// <summary>In metres per second.</summary>
    private const float EdgeWind = 400;

    /// <summary>The nearest wall that reaches a place, or null.</summary>
    public Squall? SquallAt(WorldPosition position) => atlas.Walls
        .Select(wall => new Squall(wall, wall.DistanceTo(position)))
        .Where(squall => squall.Intensity > 0)
        .MinBy(squall => squall.Distance);

    public Air AirAt(WorldPosition position, Vector3 breeze)
    {
        Squall? squall = SquallAt(position);
        Vector3 edge = EdgeAt(position);
        if (squall is null)
        {
            return new Air(breeze + edge, edge, Squall: null);
        }

        Vector3 wind = squall.Wall.WindAt(position);
        return new Air(Vector3.Lerp(breeze, wind, squall.Intensity) + edge, (wind * squall.Intensity) + edge, squall);
    }

    private Vector3 EdgeAt(WorldPosition position)
    {
        double limit = (atlas.EdgeLength / 2.0) - EdgeWidth;
        return new Vector3(Back(position.X, limit), -Pressure(position.Y - Ceiling), Back(position.Z, limit));
    }

    /// <summary>Blows towards the middle of the world.</summary>
    private static float Back(double place, double limit) => -Math.Sign(place) * Pressure(Math.Abs(place) - limit);

    private static float Pressure(double depth)
    {
        float share = (float)Math.Clamp(depth / EdgeWidth, 0, 1);
        return share * share * EdgeWind;
    }
}
