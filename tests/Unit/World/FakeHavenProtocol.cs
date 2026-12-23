using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHavenProtocol : IHavenProtocol
{
    public ComponentPayload StartTeleporter() => new(new ComponentId(8052), []);

    public ComponentPayload DescribeCountdown(TimeSpan remaining) => new(new ComponentId(8052), []);

    public ComponentPayload Describe(PlayerEntity player) => new(new ComponentId(8055), []);
}
