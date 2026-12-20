using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>What a new character has: the clothes chosen in the lobby, and the configured items.</summary>
public sealed class StartingKit(IItemCatalog catalog, WorldOptions options)
{
    public Inventory For(Character character)
    {
        Inventory inventory = new();
        foreach (ItemStack garment in ChosenClothes.Of(character, catalog))
        {
            inventory.Add(garment);
            inventory.Wear(inventory.Items[^1].Id);
        }

        foreach ((string itemType, int amount) in options.StartingItems)
        {
            ItemType type = catalog.Find(itemType)
                ?? throw new InvalidOperationException($"The starting item '{itemType}' does not exist.");
            if (!inventory.Add(new ItemStack(type, amount)))
            {
                throw new InvalidOperationException($"The starting items do not fit in the inventory, beginning with '{itemType}'.");
            }
        }

        return inventory;
    }
}
