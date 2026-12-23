using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Knowing;

/// <summary>Translates between knowledge and the game's components.</summary>
public interface IKnowledgeProtocol
{
    /// <summary>Returns the nodes of the knowledge tree that the player wants to buy.</summary>
    IReadOnlyList<string> ReadSpending(ComponentPayload update);

    /// <summary>Returns the schematics that the player wants to forget.</summary>
    IReadOnlyList<string> ReadForgetting(ComponentPayload update);

    ComponentPayload DescribeSpending(Knowledge knowledge, SpendingOutcome outcome);

    /// <summary>Tells how much knowledge there is to spend.</summary>
    ComponentPayload DescribePoints(Knowledge knowledge);

    ComponentPayload DescribeMemory(SchematicMemory memory);
}
