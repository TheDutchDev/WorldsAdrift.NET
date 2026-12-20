using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class SpendAmmunition(WorldSessions sessions, IFirearmProtocol protocol, InventoryKeeper keeper)
    : PlayerRequestHandler(PlayerComponents.Firing, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        Inventory inventory = session.Player.Inventory;
        if (protocol.CountShots(update) > 0
            && session.Player.SelectedItem?.Stack.Type.Firearm is { } firearm
            && inventory.Items.FirstOrDefault(item => item.Stack.Type.Id == firearm.Ammunition) is { } bullets
            && inventory.Take(bullets.Id, amount: 1) is not null)
        {
            keeper.Commit(session);
        }
    }
}
