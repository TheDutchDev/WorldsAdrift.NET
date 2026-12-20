using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Weather;

/// <summary>The wind that the client assumes when nobody tells it about the weather.</summary>
public sealed class SteadyBreeze : IWeather
{
    public Vector3 WindAt(WorldPosition position) => new(1, 0, -2);
}
