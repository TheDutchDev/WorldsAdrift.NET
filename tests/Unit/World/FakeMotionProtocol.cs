using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeMotionProtocol : IMotionProtocol
{
    public static readonly ComponentId Transform = new(190602);

    public ComponentPayload Describe(WorldEntity entity, bool isAtRest) => new(Transform, []);
}
