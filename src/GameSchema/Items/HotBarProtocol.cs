using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class HotBarProtocol : IHotBarProtocol
{
    /// <summary>What the client's scripts take for "no item".</summary>
    private const int NoItem = -1;

    public int? ReadSelectedSlot(ComponentPayload update)
    {
        Option<int> slot = ((InteractAgentState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).selectedHotbar;
        return slot.HasValue ? slot.Value : null;
    }

    public ComponentPayload Describe(PlayerEntity player) => Payload.Of(new InteractAgentServerState.Update()
        .SetEquipId(player.Held is { } held ? held.Id.ToGame() : NoEntity.Id)
        .SetEquipInventoryId(player.SelectedItem?.Id ?? NoItem)
        .SetSelectedHotbarItem(player.SelectedItem is { } item ? ClientItems.Of(item) : new Option<ScalaSlottedInventoryItem>()));
}
