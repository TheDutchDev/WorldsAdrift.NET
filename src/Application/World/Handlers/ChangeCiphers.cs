using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts ciphers in learned schematics. A cipher never comes out in one piece.</summary>
public sealed class ChangeCiphers(
    WorldSessions sessions,
    IInventoryProtocol protocol,
    Teacher teacher,
    IKnowledgeProtocol knowledge,
    ICraftingProtocol crafting,
    InventoryKeeper keeper,
    WorldStage stage)
    : PlayerRequestHandler(PlayerComponents.InventoryRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (CipherChange change in protocol.ReadCiphers(update))
        {
            if (Carry(session.Player, change) is { } schematic)
            {
                stage.Update(session.Player, knowledge.DescribeMemory(session.Player.Knowledge.Memory));
                Revise(session.Player, schematic);
            }

            // The client locks the inventory until it hears back, also after a refusal.
            keeper.Commit(session);
        }
    }

    private Schematic? Carry(PlayerEntity player, CipherChange change)
    {
        if (change.ItemId is not { } itemId)
        {
            return teacher.PutCipher(player, change.SchematicId, change.Slot, cipher: null);
        }

        if (player.Inventory.Find(itemId) is not { Stack.Cipher: { } cipher }
            || teacher.PutCipher(player, change.SchematicId, change.Slot, cipher) is not { } schematic)
        {
            return null;
        }

        player.Inventory.Remove(itemId);
        return schematic;
    }

    /// <summary>The station that the player stands at may already show the schematic.</summary>
    private void Revise(PlayerEntity player, Schematic schematic)
    {
        if (player.Using is IWorkplace { Workbench: { } workbench } && workbench.Revise(schematic))
        {
            stage.Update(player.Using, crafting.Describe(workbench));
        }
    }
}
