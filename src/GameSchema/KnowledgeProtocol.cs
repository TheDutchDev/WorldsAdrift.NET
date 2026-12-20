using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema;

internal sealed class KnowledgeProtocol : IKnowledgeProtocol
{
    public static Map<string, int> UsesOf(Knowledge knowledge)
    {
        Map<string, int> uses = [];
        foreach ((string node, int count) in knowledge.NodeUses)
        {
            uses[node] = count;
        }

        return uses;
    }

    public IReadOnlyList<string> ReadSpending(ComponentPayload update) =>
        [.. ((KnowledgeClientState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).useNode.Select(use => use.id)];

    public IReadOnlyList<string> ReadForgetting(ComponentPayload update) =>
        [.. ((SchematicsUnlearnerState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data))
            .requestUnlearn.Select(request => request.clientSchematicsId)];

    public ComponentPayload DescribeSpending(Knowledge knowledge, SpendingOutcome outcome) => Payload.Of(new KnowledgeServerState.Update()
        .SetKnowledge(knowledge.Points)
        .SetKnowledgeNodeUses(UsesOf(knowledge))
        .AddKnowledgeUseResponse(new KnowledgeUseResponse(ToClient(outcome))));

    public ComponentPayload DescribeMemory(SchematicMemory memory) => Payload.Of(new SchematicsLearnerClientState.Update()
        .SetLearnedSchematics(ClientSchematics.ReferencesTo(memory.Schematics))
        .SetMaxInventorySchematics(memory.SlotsFor(CraftingPlace.Gauntlet))
        .SetMaxPhysicalSchematics(memory.SlotsFor(CraftingPlace.AssemblyStation))
        .SetMaxCookingSchematics(memory.SlotsFor(CraftingPlace.Fire))
        .SetMaxClothingSchematics(memory.SlotsFor(CraftingPlace.Loom)));

    private static KnowledgeUseResponseType ToClient(SpendingOutcome outcome) => outcome switch
    {
        SpendingOutcome.Success => KnowledgeUseResponseType.Success,
        SpendingOutcome.NodeLocked => KnowledgeUseResponseType.NodeLocked,
        SpendingOutcome.NodeExhausted => KnowledgeUseResponseType.PastMaxUses,
        SpendingOutcome.NotEnoughKnowledge => KnowledgeUseResponseType.NotEnoughKnowledge,
        SpendingOutcome.MemoryFull => KnowledgeUseResponseType.FullInventory,
        _ => KnowledgeUseResponseType.InexistentNode,
    };
}
