using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Knowing;

/// <summary>Teaches players schematics, and keeps what they know.</summary>
public sealed class Teacher(
    IKnowledgeTree tree, ISchematicCatalog schematics, Designer designer, IKnowledgeRepository repository)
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
    public bool Teach(PlayerEntity player, string schematicId)
    {
        SchematicMemory memory = player.Knowledge.Memory;
        if (schematics.Find(schematicId) is not { IsCommon: false } schematic
            || memory.Find(schematicId) is not null
            || !memory.HasRoomFor([schematic]))
        {
            return false;
        }

        memory.Learn([schematic]);
        Save(player);
        return true;
    }

    public void MakeForget(PlayerEntity player, string schematicId)
    {
        if (player.Knowledge.Memory.Forget(schematicId))
        {
            Save(player);
        }
    }

    private IReadOnlyCollection<Schematic> SchematicsOf(KnowledgeNode node)
    {
        IEnumerable<Schematic> known = node.Teaches.Select(id =>
            schematics.Find(id) ?? throw new InvalidOperationException($"The schematic '{id}' does not exist."));
        return node.Designs is { } brief ? [.. known, designer.Create(brief)] : [.. known];
    }

    private void Save(PlayerEntity player) => repository.Save(player.Character.Uid, player.Knowledge);
}
