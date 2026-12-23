using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeClockProtocol : IClockProtocol
{
    public ComponentPayload DescribeTime() => new(new ComponentId(1041), []);
}
