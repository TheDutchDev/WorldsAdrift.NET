using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes an item out of the inventory and puts it where the player wants it.</summary>
public sealed class PlaceItem(WorldSessions sessions, InventoryKeeper keeper, IPlacingProtocol protocol, PlacedItems placed)
    : PlayerRequestHandler(PlayerComponents.Placing, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (PlaceRequest request in protocol.Read(update))
        {
            if (request.ItemId == session.Player.PlacingItemId
                && session.Player.Inventory.Take(request.ItemId, amount: 1) is { } item)
            {
                placed.Add(new PlacedItem(item, request.Position, request.Rotation, Contents: []) { Members = [session.Player.Character.Uid] });
            }

            keeper.Commit(session);
        }
    }
}
