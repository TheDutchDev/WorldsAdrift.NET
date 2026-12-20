using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>The inventories a player can reach: what the player carries, and the container that is open.</summary>
public sealed class InventoryAccess(PlayerEntity player)
{
    public Inventory Own => player.Inventory;

    public Inventory? Find(EntityId owner)
    {
        if (owner == player.Id)
        {
            return Own;
        }

        return player.Using is IContainer container && player.Using.Id == owner ? container.Contents : null;
    }
}
