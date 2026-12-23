using Bossa.Travellers.Clock;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.GameSchema;

internal sealed class ClockProtocol(TimeProvider clock) : IClockProtocol
{
    public ComponentPayload DescribeTime() =>
        Payload.Of(new FSimTimeState.Update().SetEpochTime(clock.GetUtcNow().ToUnixTimeMilliseconds()));
}
