using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class InventoryProtocol : IInventoryProtocol
{
    public IReadOnlyList<InventoryChange> Read(ComponentPayload request)
    {
        InventoryModificationState.Update update = UpdateIn(request);
        return
        [
            .. ReadMoves(update),
            .. Changes(update.removeItem, (inventories, removal) =>
                inventories.Find(removal.inventoryEntityId.ToDomain())?.Remove(removal.itemId) ?? false),
            .. Changes(update.equipWearable, (inventories, garment) => inventories.Own.Wear(garment.itemId)),
            .. Changes(update.equipTool, (inventories, tool) => inventories.Own.Wear(tool.itemId)),
            .. Changes(update.unequipWearable, (inventories, garment) =>
                Enum.TryParse(garment.slotType, out WearableSlot slot) && inventories.Own.TakeOff(slot)),
            .. Changes(update.assignToHotBar, (inventories, tool) => inventories.Own.AssignToHotBar(tool.itemId, tool.slotIndex)),
            .. Changes(update.removeFromHotBar, (inventories, tool) => inventories.Own.RemoveFromHotBar(tool.slotIndex)),
        ];
    }

    public IReadOnlyList<ItemReference> ReadLearning(ComponentPayload request) =>
        [.. UpdateIn(request).tryToLearn.Select(item => new ItemReference(item.inventoryEntityId.ToDomain(), item.itemId))];

    public IReadOnlyList<ItemReference> ReadScrapping(ComponentPayload request) =>
        [.. UpdateIn(request).tryToConsume.Select(item => new ItemReference(item.inventoryEntityId.ToDomain(), item.itemId))];

    /// <summary>The purchased items in the "lock box" do not exist here, so nothing can be taken from it.</summary>
    public IReadOnlyList<CipherChange> ReadCiphers(ComponentPayload request)
    {
        InventoryModificationState.Update update = UpdateIn(request);
        return
        [
            .. update.installCipher.Where(cipher => !cipher.isLockboxItem)
                .Select(cipher => new CipherChange(ClientSchematics.IdIn(cipher.clientSchematicId), cipher.slotIndex, cipher.itemId)),
            .. update.destroyCipher.Select(cipher =>
                new CipherChange(ClientSchematics.IdIn(cipher.clientSchematicId), cipher.slotIndex, ItemId: null)),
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
            Payload.Of(new ToolState.Update().SetUnlockedTools(Gauntlet.UnlockedFor(inventory))),
        ];
    }

    public ComponentPayload DescribeContents(Inventory contents) =>
        Payload.Of(new InventoryState.Update().SetInventoryList(ClientItems.In(contents)));

    private static InventoryModificationState.Update UpdateIn(ComponentPayload request) =>
        (InventoryModificationState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);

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
