using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeKnowledgeTree : IKnowledgeTree
{
    public IReadOnlyCollection<KnowledgeNode> Nodes { get; } =
    [
        new KnowledgeNode("Basics", Cost: 20, UsesToUnlock: 1, Parents: []) { Teaches = ["helm"] },
        new KnowledgeNode("Engines", Cost: 10, UsesToUnlock: 3, Parents: ["Basics"]) { Designs = new DesignBrief("engine", Rarity.Common) },
        new KnowledgeNode("Better engines", Cost: 10, UsesToUnlock: 3, Parents: ["Engines"]) { Designs = new DesignBrief("engine", Rarity.Common) },
        new KnowledgeNode("Engine cipher", Cost: 10, UsesToUnlock: 1, Parents: ["Basics"]) { AddsCipherSlotTo = "engine" },
        new KnowledgeNode("Shipbuilding", Cost: 25, UsesToUnlock: 1, Parents: []),
        new KnowledgeNode("Memory", Cost: 5, UsesToUnlock: 1, Parents: []) { AddsSlots = 1, CostGrowth = 10, HighestCost = 20, MaximumUses = 3 },
    ];

    public KnowledgeNode? Find(string id) => Nodes.SingleOrDefault(node => node.Id == id);
}
