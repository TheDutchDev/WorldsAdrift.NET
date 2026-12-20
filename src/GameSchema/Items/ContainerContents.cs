using Bossa.Travellers.Inventory;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>Describes what is in a box, chest or barrel.</summary>
internal static class ContainerContents
{
    public static InventoryState.Data Of(IContainer container) => new(
        updateSequence: 0,
        jsonData: "{}",
        inventoryList: ClientItems.In(container.Contents),
        lockBoxItems: [],
        width: container.Contents.Grid.Width,
        height: container.Contents.Grid.Height,
        allowedItems: [],
        hasBelt: false,
        beltRow: 0);
}
