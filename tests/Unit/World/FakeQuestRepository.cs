using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeQuestRepository : IQuestRepository
{
    private readonly Dictionary<CharacterUid, QuestLog> _saved = [];

    public QuestLog? Find(CharacterUid character) => _saved.GetValueOrDefault(character);

    public void Save(CharacterUid character, QuestLog quests) => _saved[character] = quests;

    public void Delete(CharacterUid character) => _saved.Remove(character);
}
