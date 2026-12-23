using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Questing;

public interface IQuestProtocol
{
    /// <summary>Applies what the client says about the quests. It only mentions what is different.</summary>
    QuestLog ReadProgress(ComponentPayload update, QuestLog before);

    /// <summary>Asks the client to complete quests, whether they are running or not.</summary>
    ComponentPayload Finish(IReadOnlyCollection<int> quests);

    /// <summary>Asks the client to begin a quest at some step.</summary>
    ComponentPayload Begin(QuestProgress progress);
}
