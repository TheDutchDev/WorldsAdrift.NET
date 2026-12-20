using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeMealProtocol : IMealProtocol
{
    public bool ReadBite(ComponentPayload update) => true;

    public ComponentPayload DescribeRest(int amount) => new(new ComponentId(4335), []);
}
