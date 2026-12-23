using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeConditionProtocol : IConditionProtocol
{
    public IReadOnlyList<ComponentPayload> Describe(WorldEntity entity, Condition condition) => [new(new ComponentId(1016), [])];

    public ComponentPayload DescribeEnd() => new(new ComponentId(1016), []);
}
