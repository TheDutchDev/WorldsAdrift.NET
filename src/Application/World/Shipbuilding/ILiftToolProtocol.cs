using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Reads what a player does with the lift tool.</summary>
public interface ILiftToolProtocol
{
    IReadOnlyList<EntityId> ReadLifted(ComponentPayload update);

    /// <summary>Whether the player lets go of the part, so that it stays where it was. It comes the same way as what is lifted.</summary>
    bool ReadCancelled(ComponentPayload update);

    IReadOnlyList<AttachRequest> ReadAttached(ComponentPayload update);

    IReadOnlyList<DropRequest> ReadDropped(ComponentPayload update);

    /// <summary>Tells the client which part it is moving.</summary>
    ComponentPayload Describe(PlayerEntity player);
}
