using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>
/// Tells the client which quests a player has done without following them. The client keeps the quests itself and reports
/// back what changed. It can end and begin quests on request, but not move on to another step.
/// </summary>
public sealed class SkipLessons(WorldSessions sessions, ShipLessons lessons, IQuestProtocol protocol, WorldStage stage)
    : IEventHandler<KnowledgeSpent>, IEventHandler<ShipsChanged>
{
    public void Handle(KnowledgeSpent @event) => Skip(@event.Session);

    public void Handle(ShipsChanged @event)
    {
        foreach (PlayerSession session in sessions.All)
        {
            Skip(session);
        }
    }

    private void Skip(PlayerSession session)
    {
        QuestLog before = session.Player.Quests;
        QuestLog after = lessons.Skip(session.Player);
        int[] finished = [.. after.Completed.Except(before.Completed)];
        if (finished.Length > 0)
        {
            stage.Update(session.Player, protocol.Finish(finished));
        }

        foreach (QuestProgress progress in after.Running.Where(progress => !before.IsRunning(progress.Quest)))
        {
            stage.Update(session.Player, protocol.Begin(progress));
        }
    }
}
