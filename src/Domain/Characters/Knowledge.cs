using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Domain.Characters;

/// <summary>What a character learned, and the knowledge that is left to learn more.</summary>
public sealed class Knowledge(
    int points = 0,
    int lifetimePoints = 0,
    IEnumerable<DatabankId>? databanks = null,
    IReadOnlyDictionary<string, int>? nodeUses = null,
    SchematicMemory? memory = null,
    IEnumerable<LoreId>? lore = null)
{
    private readonly HashSet<DatabankId> _databanks = [.. databanks ?? []];
    private readonly HashSet<LoreId> _lore = [.. lore ?? []];
    private readonly Dictionary<string, int> _nodeUses = new(nodeUses ?? new Dictionary<string, int>());

    /// <summary>What is left to spend.</summary>
    public int Points { get; private set; } = points;

    /// <summary>Everything that was ever gained.</summary>
    public int LifetimePoints { get; private set; } = lifetimePoints;

    public IReadOnlyCollection<DatabankId> Databanks => _databanks;

    /// <summary>The pieces of old writings in the log book.</summary>
    public IReadOnlyCollection<LoreId> Lore => _lore;

    /// <summary>How often each node of the knowledge tree was bought.</summary>
    public IReadOnlyDictionary<string, int> NodeUses => _nodeUses;

    public SchematicMemory Memory { get; } = memory ?? new SchematicMemory();

    public bool Knows(DatabankId databank) => _databanks.Contains(databank);

    /// <summary>Returns false when there is nothing new in it.</summary>
    public bool Learn(DatabankId databank, int points) => _databanks.Add(databank) && Gain(points);

    /// <summary>Returns false when the piece is in the log book already.</summary>
    public bool Collect(LorePiece piece) => _lore.Add(piece.Id) && Gain(piece.Knowledge);

    /// <summary>Buys a node. Nothing changes unless it succeeds.</summary>
    /// <param name="node">What to buy.</param>
    /// <param name="tree">Where to find the nodes that have to be unlocked first.</param>
    /// <param name="schematics">What the node teaches this time.</param>
    public SpendingOutcome Spend(KnowledgeNode node, IKnowledgeTree tree, IReadOnlyCollection<Schematic> schematics)
    {
        int uses = UsesOf(node.Id);
        int cost = node.CostAfter(uses);
        if (!node.Parents.All(parent => IsUnlocked(tree.Find(parent))))
        {
            return SpendingOutcome.NodeLocked;
        }

        if (node.IsExhaustedAfter(uses))
        {
            return SpendingOutcome.NodeExhausted;
        }

        if (Points < cost)
        {
            return SpendingOutcome.NotEnoughKnowledge;
        }

        if (!Memory.HasRoomFor(schematics))
        {
            return SpendingOutcome.MemoryFull;
        }

        Points -= cost;
        _nodeUses[node.Id] = uses + 1;
        Memory.AddSlots(node.AddsSlots);
        Memory.Learn(schematics);
        if (node.AddsCipherSlotTo is { } group)
        {
            Memory.AddCipherSlot(group);
        }

        return SpendingOutcome.Success;
    }

    private bool Gain(int points)
    {
        Points += points;
        LifetimePoints += points;
        return true;
    }

    private bool IsUnlocked(KnowledgeNode? node) => node is not null && UsesOf(node.Id) >= node.UsesToUnlock;

    private int UsesOf(string node) => _nodeUses.GetValueOrDefault(node);
}
