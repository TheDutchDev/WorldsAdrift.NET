using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

public interface IInteractionProtocol
{
    /// <summary>Returns what the player pressed the use key on, and what for.</summary>
    IReadOnlyList<EntityUse> ReadUsed(ComponentPayload update);

    /// <summary>Returns the shipyards of which the player wants to take the ship apart.</summary>
    IReadOnlyList<EntityId> ReadReclaimed(ComponentPayload update);

    /// <summary>Returns whether the player stops using what is in use.</summary>
    bool ReadReleased(ComponentPayload update);

    /// <summary>Tells that the player begins to use the entity.</summary>
    ComponentPayload Occupied(WorldEntity entity, PlayerEntity player, Purpose purpose);

    /// <summary>Tells that nobody uses the entity any more.</summary>
    ComponentPayload Vacated();

    /// <summary>Tells that nobody can use the entity any more.</summary>
    ComponentPayload Withdrawn();

    /// <summary>Tells what the player uses.</summary>
    ComponentPayload DescribeUse(PlayerEntity player);
}
