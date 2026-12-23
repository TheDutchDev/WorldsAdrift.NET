using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Weather;

public interface IWeather
{
    Air AirAt(WorldPosition position);
}
