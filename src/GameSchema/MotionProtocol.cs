using Improbable.Corelibrary.Transforms;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class MotionProtocol : IMotionProtocol
{
    public ComponentPayload Describe(WorldEntity entity, bool isAtRest) =>
        Payload.Of(Transforms.ChangeOf(entity, isAtRest));
}
