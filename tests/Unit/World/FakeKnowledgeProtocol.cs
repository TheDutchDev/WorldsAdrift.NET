using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

/// <summary>Uses recognizable ids, which are not those of the game.</summary>
internal sealed class FakeKnowledgeProtocol : IKnowledgeProtocol
{
    /// <summary>What the next request names.</summary>
    public string Request { get; set; } = string.Empty;

    public SpendingOutcome? LastOutcome { get; private set; }

    public IReadOnlyList<string> ReadSpending(ComponentPayload update) => [Request];

    public IReadOnlyList<string> ReadForgetting(ComponentPayload update) => [Request];

    public ComponentPayload DescribeSpending(Knowledge knowledge, SpendingOutcome outcome)
    {
        LastOutcome = outcome;
        return new ComponentPayload(new ComponentId(21), []);
    }

    public ComponentPayload DescribePoints(Knowledge knowledge) => new(new ComponentId(21), []);

    public ComponentPayload DescribeMemory(SchematicMemory memory) => new(new ComponentId(22), []);
}
