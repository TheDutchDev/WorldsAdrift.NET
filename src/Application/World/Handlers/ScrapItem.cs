using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes apart what a player carries. Nothing is lost when there is no room for what it gives.</summary>
public sealed class ScrapItem(WorldSessions sessions, IInventoryProtocol protocol, Scrapper scrapper, InventoryKeeper keeper)
    : PlayerRequestHandler(PlayerComponents.InventoryRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        Inventory inventory = session.Player.Inventory;
        foreach (ItemReference reference in protocol.ReadScrapping(update).Where(reference => reference.Owner == session.Player.Id))
        {
            if (inventory.Find(reference.ItemId) is { IsWorn: false } item && scrapper.Scrap(item.Stack) is { } remains && inventory.Add(remains))
            {
                inventory.Remove(item.Id);
            }

            // The client locks the inventory until it hears back, also after a refusal.
            keeper.Commit(session);
        }
    }
}
