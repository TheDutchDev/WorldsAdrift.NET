using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Buys something in the knowledge tree.</summary>
public sealed class SpendKnowledge(WorldSessions sessions, Teacher teacher, IKnowledgeProtocol protocol, WorldStage stage, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Spending, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (string node in protocol.ReadSpending(update))
        {
            SpendingOutcome outcome = teacher.Spend(session.Player, node);
            stage.Update(
                session.Player,
                protocol.DescribeMemory(session.Player.Knowledge.Memory),
                protocol.DescribeSpending(session.Player.Knowledge, outcome));
            if (outcome == SpendingOutcome.Success)
            {
                events.Publish(new KnowledgeSpent(session));
            }
        }
    }
}
