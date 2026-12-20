using Bossa.Travellers.Inventory;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class InventoryProtocol : IInventoryProtocol
{
    public IReadOnlyList<InventoryChange> Read(ComponentPayload request)
    {
        var update = (InventoryModificationState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);
        return
        [
            .. ReadMoves(update),
            .. Changes(update.removeItem, (inventories, removal) =>
                inventories.Find(removal.inventoryEntityId.ToDomain())?.Remove(removal.itemId) ?? false),
            .. Changes(update.equipWearable, (inventories, garment) => inventories.Own.Wear(garment.itemId)),
            .. Changes(update.unequipWearable, (inventories, garment) =>
                Enum.TryParse(garment.slotType, out WearableSlot slot) && inventories.Own.TakeOff(slot)),
            .. Changes(update.assignToHotBar, (inventories, tool) => inventories.Own.AssignToHotBar(tool.itemId, tool.slotIndex)),
            .. Changes(update.removeFromHotBar, (inventories, tool) => inventories.Own.RemoveFromHotBar(tool.slotIndex)),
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

    public ComponentPayload DescribeContents(Inventory contents) =>
        Payload.Of(new InventoryState.Update().SetInventoryList(ClientItems.In(contents)));

    private static IEnumerable<InventoryChange> ReadMoves(InventoryModificationState.Update update) =>
    [
        .. Changes(update.moveItem, (inventories, move) =>
            inventories.Find(move.inventoryEntityId.ToDomain())
                ?.Move(move.itemId, new GridPosition(move.xPos, move.yPos, move.rotate)) ?? false),
        .. Changes(update.crossInventoryMoveItem, (inventories, move) => Between(
            inventories, move.srcInventoryEntityId, move.destInventoryEntityId,
            (from, to) => from.MoveTo(to, move.srcItemId, new GridPosition(move.xPos, move.yPos, move.rotate)))),
        .. Changes(update.splitItemStack, (inventories, split) => Between(
            inventories, split.srcInventoryEntityId, split.destInventoryEntityId,
            (from, to) => from.SplitTo(
                to, split.srcItemId, split.newItemAmount, new GridPosition(split.newItemXPos, split.newItemYPos, split.newItemRotated)))),
        .. Changes(update.moveAll, (inventories, move) => Between(
            inventories, move.srcInventoryEntityId, move.destInventoryEntityId, (from, to) => from != to && from.MoveAllTo(to))),
    ];

    private static bool Between(
        InventoryAccess inventories, Improbable.EntityId from, Improbable.EntityId to, Func<Inventory, Inventory, bool> change) =>
        inventories.Find(from.ToDomain()) is { } source
        && inventories.Find(to.ToDomain()) is { } target
        && change(source, target);

    private static IEnumerable<InventoryChange> Changes<TRequest>(IEnumerable<TRequest> requests, Func<InventoryAccess, TRequest, bool> change) =>
        requests.Select<TRequest, InventoryChange>(request => inventories => change(inventories, request));
}
