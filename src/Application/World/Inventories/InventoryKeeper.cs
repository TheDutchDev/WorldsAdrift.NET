using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Finishes every change to a player's inventory: it is saved, the client gets to see it, and others can react to it.</summary>
public sealed class InventoryKeeper(PlayerInventories inventories, IInventoryProtocol protocol, WorldStage stage, IEventBus events)
{
    public void Commit(PlayerSession session)
    {
        inventories.Save(session.Player);
        Show(session.Player);
        events.Publish(new InventoryChanged(session));
    }

    public void Show(PlayerEntity player) => stage.Update(player, protocol.Describe(player.Inventory));
}
