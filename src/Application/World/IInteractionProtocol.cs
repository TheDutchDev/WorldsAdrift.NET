using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

public interface IInteractionProtocol
{
    /// <summary>Returns the entities on which the player pressed the use key.</summary>
    IReadOnlyList<EntityId> ReadUsed(ComponentPayload update);
}
