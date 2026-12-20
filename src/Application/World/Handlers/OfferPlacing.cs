using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a player choose a place for the selected item, if it is one that can be put down.</summary>
public sealed class OfferPlacing(WorldStage stage, IPlacingProtocol protocol)
    : IEventHandler<HotBarSlotSelected>, IEventHandler<InventoryChanged>
{
    public void Handle(HotBarSlotSelected @event) => Refresh(@event.Session.Player);

    /// <summary>The selected item may have been moved, dropped or put down.</summary>
    public void Handle(InventoryChanged @event) => Refresh(@event.Session.Player);

    private void Refresh(PlayerEntity player)
    {
        Item? item = player.SelectedItem is { Stack.Type.Placement: not null } placeable ? placeable : null;
        if (item?.Id == player.PlacingItemId)
        {
            return;
        }

        player.PlacingItemId = item?.Id;
        stage.Update(player, item is null ? protocol.Withdraw() : protocol.Offer(item, item.Stack.Type.Placement!));
    }
}
