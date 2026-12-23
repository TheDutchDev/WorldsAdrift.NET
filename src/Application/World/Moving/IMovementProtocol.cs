using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Moving;

public interface IMovementProtocol
{
    Movement ReadMovement(ComponentPayload update);

    /// <summary>Tells whether a ship carries the player along, and where the player is.</summary>
    ComponentPayload DescribePlace(PlayerEntity player);
}
