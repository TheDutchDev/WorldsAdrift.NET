using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Translates between the inventory and the game's components.</summary>
public interface IInventoryProtocol
{
    /// <summary>Returns the changes the player asks for. Requests about features that are still to be built are left out.</summary>
    IReadOnlyList<InventoryChange> Read(EntityId player, ComponentPayload request);

    IReadOnlyList<ComponentPayload> Describe(Inventory inventory);
}
