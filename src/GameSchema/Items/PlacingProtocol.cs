using Bossa.Travellers.Items;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class PlacingProtocol : IPlacingProtocol
{
    /// <summary>The client's names for the ground of an island, for things, and for everything together.</summary>
    private const string OnTheGround = "Terrain";
    private const string OnThings = "Entity,ShipSurfaces";
    private const string Anywhere = "All";

    /// <summary>The client takes the item out of its own view of the inventory, and shows no second one to put down.</summary>
    private const bool UsesUpItem = true;

    public ComponentPayload Offer(Item item, Placement placement) => Payload.Of(new ItemPlacementAgentState.Update()
        .SetPlacing(true)
        .SetPlacingItemId(item.Id)
        .SetPlacingType(SurfacesFor(placement))
        .SetConsumeItemOnPlacement(UsesUpItem)
        .AddStartPlacingItemEvent(new StartPlacingItemEvent(item.Id, placement.Prefab, SurfacesFor(placement), placement.SecondsToPlace)));

    public ComponentPayload Withdraw() => Payload.Of(new ItemPlacementAgentState.Update()
        .SetPlacing(false)
        .AddStopPlacingItemEvent(new StopPlacingItemEvent()));

    public IReadOnlyList<PlaceRequest> Read(ComponentPayload update)
    {
        var placing = (ItemPlacingState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. placing.placeItemEvent.Select(place => new PlaceRequest(
                place.placeableItemId,
                place.globalPosition.ToPosition(),
                place.globalRotation.ToRotation(),
                place.parent.Id > 0 ? place.parent.ToDomain() : null,
                new LocalPlace(place.localPosition.ToVector3(), place.relativeRotation.ToRotation()))),
        ];
    }

    private static string SurfacesFor(Placement placement) => placement.Kind switch
    {
        PlacementKind.Bomb or PlacementKind.Compass => Anywhere,
        PlacementKind.Lifter => OnThings,
        _ => OnTheGround,
    };
}
