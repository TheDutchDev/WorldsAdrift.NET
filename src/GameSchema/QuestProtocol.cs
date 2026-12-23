using Bossa.Travellers.Player;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.GameSchema;

internal sealed class QuestProtocol : IQuestProtocol
{
    public static PlayerQuestState.Data StateOf(QuestLog quests) =>
        new([.. quests.Running.Select(progress => new Quest(progress.Quest, progress.Step))], [.. quests.Completed]);

    public ComponentPayload Finish(IReadOnlyCollection<int> quests) =>
        Payload.Of(new PlayerQuestRequestState.Update().AddDebugCompleteQuests(new QuestIds([.. quests])));

    public ComponentPayload Begin(QuestProgress progress) =>
        Payload.Of(new PlayerQuestRequestState.Update().AddStartQuest(new Quest(progress.Quest, progress.Step)));

    public QuestLog ReadProgress(ComponentPayload update, QuestLog before)
    {
        var progress = (PlayerQuestState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return new QuestLog(
            progress.runningQuests.HasValue
                ? [.. progress.runningQuests.Value.Select(quest => new QuestProgress(quest.questId, quest.currentStep))]
                : before.Running,
            progress.completedQuests.HasValue ? [.. progress.completedQuests.Value] : before.Completed);
    }
}
