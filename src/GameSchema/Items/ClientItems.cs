using Bossa.Travellers.Inventory;
using Improbable.Collections;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>An inventory in the client's format.</summary>
internal static class ClientItems
{
    private const string NotWorn = "None";
    private const int Nowhere = -1;

    /// <summary>The scanner is one of the gauntlet's modes once it is worn.</summary>
    public static Improbable.Collections.List<ScalaSlottedInventoryItem> Of(Inventory inventory) =>
        [.. Gauntlet.Modes.Select(GauntletItem), .. inventory.Items.Where(item => item != inventory.Scanner).Select(Of)];

    /// <summary>A container has no gauntlet in it.</summary>
    public static Improbable.Collections.List<ScalaSlottedInventoryItem> In(Inventory container) => [.. container.Items.Select(Of)];

    /// <summary>The client reserves the first 100 item ids for items that are always worn.</summary>
    private static ScalaSlottedInventoryItem GauntletItem(ItemDescription item, int hotBarSlot) => new(
        itemId: hotBarSlot + 1,
        item.ItemTypeId,
        amount: 1,
        slotType: NotWorn,
        utilitySlotNum: Nowhere,
        xPosition: Nowhere,
        yPosition: Nowhere,
        rotated: false,
        hotBarSlotNum: hotBarSlot,
        timeToBuild: 0,
        quality: 0,
        lockBoxItem: false,
        meta: [],
        rarity: 0);

    public static ScalaSlottedInventoryItem Of(Item item) => new(
        item.Id,
        item.Stack.Type.Id,
        item.Stack.Amount,
        slotType: item.IsWorn ? item.Stack.Type.Slot.ToString() : NotWorn,
        utilitySlotNum: Nowhere,
        xPosition: item.Position?.X ?? Nowhere,
        yPosition: item.Position?.Y ?? Nowhere,
        rotated: item.Position?.IsRotated ?? false,
        hotBarSlotNum: item.HotBarSlot ?? Nowhere,
        timeToBuild: 0,
        item.Stack.Quality,
        lockBoxItem: false,
        meta: ItemProperties.Of(item.Stack),
        ItemProperties.RarityOf(item.Stack));
}
