using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>Describes an item type. The property names are those of the client's InventoryItemData.</summary>
internal sealed record ItemDescription(
    string ItemTypeId,
    string Name,
    string Category,
    string IconName,
    int StackingMax,
    int NumOfSlotsWidth,
    int NumOfSlotsHeight,
    bool Equippable,
    string Wearable)
{
    public static ItemDescription Of(ItemType type) => new(
        type.Id, type.Name, type.Category, type.Icon, type.StackLimit, type.Width, type.Height, type.FitsHotBar, type.Slot.ToString());
}
