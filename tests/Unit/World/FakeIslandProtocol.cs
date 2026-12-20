using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeIslandProtocol : IIslandProtocol
{
    public IReadOnlyList<ComponentPayload> Describe(IslandEntity island) => [new(new ComponentId(1041), [])];

    public ComponentPayload DescribeDatabanks(PlayerEntity player) => new(new ComponentId(1088), []);
}
