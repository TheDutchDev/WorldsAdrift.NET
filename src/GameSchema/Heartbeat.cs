using Bossa.Travellers.Devconsole;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class Heartbeat : IHeartbeat
{
    private long _tick;

    public ComponentPayload Next() => new(
        PlayerComponents.Heartbeat,
        ComponentCodec.SerializeUpdate(PlayerComponents.Heartbeat.Value, new DevelopmentConsoleState.Update().SetGsimHealthCheckTick(++_tick)));
}
