using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHeartbeat : IHeartbeat
{
    public ComponentPayload Next() => new(PlayerComponents.Heartbeat, []);
}
