using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes an item out of the inventory and puts it where the player wants it.</summary>
public sealed class PlaceItem(
    WorldSessions sessions, InventoryKeeper keeper, IPlacingProtocol protocol, PlacedItems placed, Mounts mounts, LandRegistry land)
    : PlayerRequestHandler(PlayerComponents.Placing, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (PlaceRequest request in protocol.Read(update))
        {
            if (request.ItemId == session.Player.PlacingItemId && session.Player.Inventory.Find(request.ItemId) is { } item)
            {
                Place(session.Player, item, request);
            }

            keeper.Commit(session);
        }
    }

    private void Place(PlayerEntity player, Item item, PlaceRequest request)
    {
        if (item.Stack.Type.Placement is { IsMounted: true })
        {
            mounts.Add(player, item, request);
            return;
        }

        bool isTower = item.Stack.Type.Placement?.Kind == PlacementKind.Tower;
        Claim? claim = isTower ? land.Stake(player, request.Position) : null;
        if (isTower == claim is not null && player.Inventory.Take(item.Id, amount: 1) is { } stack)
        {
            placed.Add(new PlacedItem(stack, request.Position, request.Rotation, Contents: []) { Members = [player.Character.Uid], Claim = claim });
        }
    }
}
