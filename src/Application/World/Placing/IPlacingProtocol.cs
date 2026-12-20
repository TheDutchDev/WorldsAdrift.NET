using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Placing;

/// <summary>Translates between placing items and the game's components.</summary>
public interface IPlacingProtocol
{
    /// <summary>Lets the player choose a place for the item.</summary>
    ComponentPayload Offer(Item item, Placement placement);

    ComponentPayload Withdraw();

    IReadOnlyList<PlaceRequest> Read(ComponentPayload update);
}
