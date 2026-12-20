using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Weather;

public interface IWeather
{
    /// <summary>Where the wind goes, in metres per second.</summary>
    Vector3 WindAt(WorldPosition position);
}
