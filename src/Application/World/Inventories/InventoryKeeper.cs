using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Finishes every change to an inventory: it is saved, the clients get to see it, and others can react to it.</summary>
public sealed class InventoryKeeper(PlayerInventories inventories, IInventoryProtocol protocol, WorldStage stage, IEventBus events)
{
    /// <summary>Also finishes a change to the container the player has open.</summary>
    public void Commit(PlayerSession session)
    {
        inventories.Save(session.Player);
        Show(session.Player);
        events.Publish(new InventoryChanged(session));
        if (session.Player.Using is IContainer)
        {
            events.Publish(new ContentsChanged(session.Player.Using));
        }
    }

    public void Show(PlayerEntity player)
    {
        stage.Update(player, protocol.Describe(player.Inventory));
        if (player.Using is IContainer container)
        {
            stage.Update(player.Using, protocol.DescribeContents(container.Contents));
        }
    }
}
