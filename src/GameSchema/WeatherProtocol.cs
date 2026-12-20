using Bossa.Travellers.Weather;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.GameSchema;

internal sealed class WeatherProtocol : IWeatherProtocol
{
    public static WeatherCellState.Data StateOf(Breeze breeze) => new(breeze.Pressure, breeze.Wind.ToGame());

    public ComponentPayload Describe(Breeze breeze) => Payload.Of(StateOf(breeze).ToUpdate());
}
