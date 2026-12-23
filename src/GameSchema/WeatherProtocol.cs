using System.Numerics;
using Bossa.Travellers.Weather;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.GameSchema;

internal sealed class WeatherProtocol : IWeatherProtocol
{
    public static WeatherCellState.Data StateOf(Breeze breeze) => new(breeze.Pressure, breeze.Wind.ToGame());

    public ComponentPayload Describe(Breeze breeze) => Payload.Of(StateOf(breeze).ToUpdate());

    public ComponentPayload DescribeBolt(WorldPosition origin, Vector3 bolt, WorldEntity struck) => Payload.Of(new LightningGeneratorState.Update()
        .AddLightningStrikeEvent(new LightningStrikeEvent(origin.ToCoordinates(), bolt.ToGame()))
        .AddLightningStrikeHitEvent(new LightningStrikeHitEvent(struck.Id.ToGame())));

    public ComponentPayload DescribeImpact() => Payload.Of(new LightningStrikableState.Update().AddHitByLightning(default));
}
