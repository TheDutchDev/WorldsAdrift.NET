using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Translates between inventories and the game's components.</summary>
public interface IInventoryProtocol
{
    /// <summary>Returns the changes the player asks for. Requests about features that are still to be built are left out.</summary>
    IReadOnlyList<InventoryChange> Read(ComponentPayload request);

    /// <summary>Tells what a player carries and wears.</summary>
    IReadOnlyList<ComponentPayload> Describe(Inventory inventory);

    /// <summary>Tells what is in a container.</summary>
    ComponentPayload DescribeContents(Inventory contents);
}
