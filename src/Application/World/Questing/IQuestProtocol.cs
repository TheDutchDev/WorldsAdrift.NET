using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Questing;

public interface IQuestProtocol
{
    /// <summary>Applies what the client says about the quests. It only mentions what is different.</summary>
    QuestLog ReadProgress(ComponentPayload update, QuestLog before);
}
