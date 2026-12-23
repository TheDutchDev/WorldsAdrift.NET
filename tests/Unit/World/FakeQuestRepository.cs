using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeQuestRepository : IQuestRepository
{
    public QuestLog? Find(CharacterUid character) => null;

    public void Save(CharacterUid character, QuestLog quests)
    {
    }

    public void Delete(CharacterUid character)
    {
    }
}
