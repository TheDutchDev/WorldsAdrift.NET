using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>
/// Carries out what a player does with the inventory and an open container. The client shows the change at once and then
/// locks both until it gets an answer, so it also gets one when the request was refused.
/// </summary>
public sealed class ChangeInventory(WorldSessions sessions, InventoryKeeper keeper, IInventoryProtocol protocol)
    : PlayerRequestHandler(PlayerComponents.InventoryRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        InventoryAccess inventories = new(session.Player);
        bool isChanged = false;
        foreach (InventoryChange change in protocol.Read(update))
        {
            isChanged |= change(inventories);
        }

        if (isChanged)
        {
            keeper.Commit(session);
        }
        else
        {
            keeper.Show(session.Player);
        }
    }
}
