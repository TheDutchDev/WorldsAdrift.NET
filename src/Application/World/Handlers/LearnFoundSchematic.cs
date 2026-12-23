using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Uses up a schematic that was found, and teaches the player what it says.</summary>
public sealed class LearnFoundSchematic(
    WorldSessions sessions, IInventoryProtocol protocol, Teacher teacher, IKnowledgeProtocol knowledge, InventoryKeeper keeper, WorldStage stage)
    : PlayerRequestHandler(PlayerComponents.InventoryRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        InventoryAccess inventories = new(session.Player);
        foreach (ItemReference reference in protocol.ReadLearning(update))
        {
            if (inventories.Find(reference.Owner) is { } inventory
                && inventory.Find(reference.ItemId)?.Stack.Schematic is { } schematic
                && teacher.Teach(session.Player, schematic))
            {
                inventory.Remove(reference.ItemId);
                stage.Update(session.Player, knowledge.DescribeMemory(session.Player.Knowledge.Memory));
            }

            // The client locks the inventory until it hears back, also after a refusal.
            keeper.Commit(session);
        }
    }
}
