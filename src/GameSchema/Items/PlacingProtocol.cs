using Bossa.Travellers.Items;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class PlacingProtocol : IPlacingProtocol
{
    /// <summary>The client's name for the ground of an island.</summary>
    private const string OnTheGround = "Terrain";

    /// <summary>The client takes the item out of its own view of the inventory, and shows no second one to put down.</summary>
    private const bool UsesUpItem = true;

    public ComponentPayload Offer(Item item, Placement placement) => Payload.Of(new ItemPlacementAgentState.Update()
        .SetPlacing(true)
        .SetPlacingItemId(item.Id)
        .SetPlacingType(OnTheGround)
        .SetConsumeItemOnPlacement(UsesUpItem)
        .AddStartPlacingItemEvent(new StartPlacingItemEvent(item.Id, placement.Prefab, OnTheGround, placement.SecondsToPlace)));

    public ComponentPayload Withdraw() => Payload.Of(new ItemPlacementAgentState.Update()
        .SetPlacing(false)
        .AddStopPlacingItemEvent(new StopPlacingItemEvent()));

    public IReadOnlyList<PlaceRequest> Read(ComponentPayload update)
    {
        var placing = (ItemPlacingState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. placing.placeItemEvent.Select(place => new PlaceRequest(
                place.placeableItemId, place.globalPosition.ToPosition(), place.globalRotation.ToRotation())),
        ];
    }
}
