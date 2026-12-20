using Bossa.Travellers.Inventory;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using EntityId = WorldsAdrift.Domain.World.EntityId;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class InventoryProtocol : IInventoryProtocol
{
    public IReadOnlyList<InventoryChange> Read(EntityId player, ComponentPayload request)
    {
        var update = (InventoryModificationState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);
        Improbable.EntityId own = new(player.Value);
        return
        [
            .. Changes(update.moveItem.Where(move => move.inventoryEntityId == own),
                (inventory, move) => inventory.Move(move.itemId, new GridPosition(move.xPos, move.yPos, move.rotate))),
            .. Changes(update.crossInventoryMoveItem.Where(move => move.srcInventoryEntityId == own && move.destInventoryEntityId == own),
                (inventory, move) => inventory.Move(move.srcItemId, new GridPosition(move.xPos, move.yPos, move.rotate))),
            .. Changes(update.splitItemStack.Where(split => split.srcInventoryEntityId == own && split.destInventoryEntityId == own),
                (inventory, split) => inventory.Split(
                    split.srcItemId, split.newItemAmount, new GridPosition(split.newItemXPos, split.newItemYPos, split.newItemRotated))),
            .. Changes(update.removeItem.Where(removal => removal.inventoryEntityId == own),
                (inventory, removal) => inventory.Remove(removal.itemId)),
            .. Changes(update.equipWearable, (inventory, garment) => inventory.Wear(garment.itemId)),
            .. Changes(update.unequipWearable, (inventory, garment) =>
                Enum.TryParse(garment.slotType, out WearableSlot slot) && inventory.TakeOff(slot)),
            .. Changes(update.assignToHotBar, (inventory, tool) => inventory.AssignToHotBar(tool.itemId, tool.slotIndex)),
            .. Changes(update.removeFromHotBar, (inventory, tool) => inventory.RemoveFromHotBar(tool.slotIndex)),
        ];
    }

    /// <summary>The client connects worn utilities to its list of active ones, so it needs that list first.</summary>
    public IReadOnlyList<ComponentPayload> Describe(Inventory inventory)
    {
        WearableUtilities utilities = WearableUtilities.Of(inventory);
        return
        [
            Payload.Of(new WearableUtilsState.Update()
                .SetItemIds(utilities.ItemIds)
                .SetHealths(utilities.Healths)
                .SetActive(utilities.Active)),
            Payload.Of(new InventoryState.Update().SetInventoryList(ClientItems.Of(inventory))),
        ];
    }

    private static IEnumerable<InventoryChange> Changes<TRequest>(IEnumerable<TRequest> requests, Func<Inventory, TRequest, bool> change) =>
        requests.Select<TRequest, InventoryChange>(request => inventory => change(inventory, request));
}
