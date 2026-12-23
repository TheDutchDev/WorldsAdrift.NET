using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Questing;

public interface IQuestRepository
{
    QuestLog? Find(CharacterUid character);

    void Save(CharacterUid character, QuestLog quests);

    void Delete(CharacterUid character);
}
