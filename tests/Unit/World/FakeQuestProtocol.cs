using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeQuestProtocol : IQuestProtocol
{
    public QuestLog ReadProgress(ComponentPayload update, QuestLog before) => before;
}
