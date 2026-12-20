using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Physics;

public interface IMotionProtocol
{
    /// <summary>Tells where something is now.</summary>
    ComponentPayload Describe(WorldEntity entity, bool isAtRest);
}
