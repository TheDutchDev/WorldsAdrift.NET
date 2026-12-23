using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeQuestProtocol : IQuestProtocol
{
    public List<int> Finished { get; } = [];

    public List<QuestProgress> Begun { get; } = [];

    public ComponentPayload Finish(IReadOnlyCollection<int> quests)
    {
        Finished.AddRange(quests);
        return new ComponentPayload(new ComponentId(8054), []);
    }

    public ComponentPayload Begin(QuestProgress progress)
    {
        Begun.Add(progress);
        return new ComponentPayload(new ComponentId(8054), []);
    }

    public QuestLog ReadProgress(ComponentPayload update, QuestLog before) => before;
}
