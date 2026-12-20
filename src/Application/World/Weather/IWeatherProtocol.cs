using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Weather;

public interface IWeatherProtocol
{
    ComponentPayload Describe(Breeze breeze);
}
