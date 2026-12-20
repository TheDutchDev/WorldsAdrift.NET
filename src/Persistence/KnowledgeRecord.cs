using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence;

/// <summary>Files of older versions only contain the first three values.</summary>
internal sealed record KnowledgeRecord(int Points, int LifetimePoints, IReadOnlyList<string> Databanks)
{
    public IReadOnlyDictionary<string, int> NodeUses { get; init; } = new Dictionary<string, int>();

    public int ExtraSlots { get; init; }

    public IReadOnlyList<string> Schematics { get; init; } = [];

    public IReadOnlyList<DesignRecord> Designs { get; init; } = [];

    public static KnowledgeRecord From(Knowledge knowledge) =>
        new(knowledge.Points, knowledge.LifetimePoints, [.. knowledge.Databanks.Select(databank => databank.Value)])
        {
            NodeUses = new Dictionary<string, int>(knowledge.NodeUses),
            ExtraSlots = knowledge.Memory.ExtraSlots,
            Schematics = [.. knowledge.Memory.Schematics.Where(schematic => schematic.Design is null).Select(schematic => schematic.Id)],
            Designs = [.. knowledge.Memory.Schematics.Where(schematic => schematic.Design is not null).Select(DesignRecord.From)],
        };

    public Knowledge ToKnowledge(ISchematicCatalog schematics, IShipPartCatalog parts) => new(
        Points,
        LifetimePoints,
        Databanks.Select(databank => new DatabankId(databank)),
        NodeUses,
        new SchematicMemory(
            ExtraSlots, Schematics.Select(schematics.Find).Concat(Designs.Select(design => design.ToSchematic(parts))).OfType<Schematic>()));
}
