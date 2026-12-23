using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Application.World.Knowing;

/// <summary>Teaches players schematics, and keeps what they know.</summary>
public sealed class Teacher(
    IKnowledgeTree tree, ISchematicCatalog schematics, Designer designer, ILoreLibrary library, IKnowledgeRepository repository)
{
    public SpendingOutcome Spend(PlayerEntity player, string nodeId)
    {
        if (tree.Find(nodeId) is not { } node)
        {
            return SpendingOutcome.UnknownNode;
        }

        SpendingOutcome outcome = player.Knowledge.Spend(node, tree, SchematicsOf(node));
        if (outcome is SpendingOutcome.Success)
        {
            Save(player);
        }

        return outcome;
    }

    /// <summary>Returns false when the player already knows it, or cannot remember any more.</summary>
    public bool Teach(PlayerEntity player, Schematic schematic)
    {
        SchematicMemory memory = player.Knowledge.Memory;
        if (schematic.IsCommon || memory.Find(schematic.Id) is not null || !memory.HasRoomFor([schematic]))
        {
            return false;
        }

        memory.Learn([schematic]);
        Save(player);
        return true;
    }

    /// <summary>Lets a player collect a piece of writing. Returns null when there is nothing new in it.</summary>
    public LorePiece? Tell(PlayerEntity player, LoreId id)
    {
        if (library.Find(id) is not { } piece || !player.Knowledge.Collect(piece))
        {
            return null;
        }

        Save(player);
        return piece;
    }

    public void MakeForget(PlayerEntity player, string schematicId)
    {
        if (player.Knowledge.Memory.Forget(schematicId))
        {
            Save(player);
        }
    }

    /// <summary>Fills or, with null, clears a slot of a schematic. Returns the changed schematic, or null when that is not possible.</summary>
    public Schematic? PutCipher(PlayerEntity player, string schematicId, int slot, Cipher? cipher)
    {
        Schematic? changed = player.Knowledge.Memory.PutCipher(schematicId, slot, cipher);
        if (changed is not null)
        {
            Save(player);
        }

        return changed;
    }

    private IReadOnlyCollection<Schematic> SchematicsOf(KnowledgeNode node)
    {
        IEnumerable<Schematic> known = node.Teaches.Select(id =>
            schematics.Find(id) ?? throw new InvalidOperationException($"The schematic '{id}' does not exist."));
        return node.Designs is { } brief ? [.. known, designer.Create(brief)] : [.. known];
    }

    private void Save(PlayerEntity player) => repository.Save(player.Character.Uid, player.Knowledge);
}
