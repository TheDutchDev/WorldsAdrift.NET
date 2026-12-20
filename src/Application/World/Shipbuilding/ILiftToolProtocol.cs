using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Reads what a player does with the lift tool.</summary>
public interface ILiftToolProtocol
{
    IReadOnlyList<EntityId> ReadLifted(ComponentPayload update);

    IReadOnlyList<AttachRequest> ReadAttached(ComponentPayload update);

    IReadOnlyList<DropRequest> ReadDropped(ComponentPayload update);

    bool ReadCancelled(ComponentPayload update);

    /// <summary>Tells the client which part it is moving.</summary>
    ComponentPayload Describe(PlayerEntity player);
}
