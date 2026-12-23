using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeCreatureProtocol : ICreatureProtocol
{
    public IReadOnlyList<ComponentPayload> DescribeMood(CreatureEntity creature) => [new(new ComponentId(1154), [])];

    public ComponentPayload DescribeHealth(CreatureEntity creature) => new(new ComponentId(1160), []);

    public IReadOnlyList<ComponentPayload> DescribeDeath(CreatureEntity creature) => [new(new ComponentId(1171), [])];
}
