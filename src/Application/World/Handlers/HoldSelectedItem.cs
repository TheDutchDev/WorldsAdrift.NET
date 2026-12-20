using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts the item in the selected hot bar slot into the player's hand, where everyone can see it.</summary>
public sealed class HoldSelectedItem(WorldStage stage, IHotBarProtocol protocol)
    : IEventHandler<HotBarSlotSelected>, IEventHandler<InventoryChanged>
{
    public void Handle(HotBarSlotSelected @event)
    {
        @event.Session.Player.SelectedHotBarSlot = @event.Slot;
        Refresh(@event.Session.Player);
    }

    /// <summary>The selected item may have been moved, dropped or used up.</summary>
    public void Handle(InventoryChanged @event) => Refresh(@event.Session.Player);

    private void Refresh(PlayerEntity player)
    {
        Item? item = player.SelectedItem;
        int slot = player.SelectedHotBarSlot;
        if (player.Held is { } held)
        {
            if (held.Item.Id == item?.Id && held.HotBarSlot == slot)
            {
                return;
            }

            stage.Remove(held);
        }
        else if (item is null)
        {
            return;
        }

        player.Held = item?.Stack.Type.HeldPrefab is { } prefab
            ? stage.Add(id => new HeldItemEntity(id, new Prefab(prefab), player, item, slot))
            : null;
        stage.Update(player, protocol.Describe(player));
    }
}
