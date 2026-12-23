using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Adds a piece of writing to a player's log book. A piece that the player already has stays what it is.</summary>
public sealed class CollectLore(
    WorldSessions sessions,
    IInventoryProtocol protocol,
    Teacher teacher,
    IKnowledgeProtocol knowledge,
    ILoreProtocol lore,
    InventoryKeeper keeper,
    WorldStage stage)
    : PlayerRequestHandler(PlayerComponents.InventoryRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        InventoryAccess inventories = new(player);
        foreach (ItemReference reference in protocol.ReadScrapping(update))
        {
            if (inventories.Find(reference.Owner) is { } inventory
                && inventory.Find(reference.ItemId)?.Stack.Lore is { } id
                && teacher.Tell(player, id) is { } piece)
            {
                inventory.Remove(reference.ItemId);
                stage.Update(player, lore.DescribeCollected(player.Knowledge, piece));
                stage.Update(player, knowledge.DescribePoints(player.Knowledge));
            }

            // The client locks the inventory until it hears back, also after a refusal.
            keeper.Commit(session);
        }
    }
}
