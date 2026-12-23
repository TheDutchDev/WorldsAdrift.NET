using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeKnowledgeRepository : IKnowledgeRepository
{
    private readonly Dictionary<CharacterUid, Knowledge> _saved = [];

    public Knowledge? Find(CharacterUid character) => _saved.TryGetValue(character, out Knowledge? knowledge)
        ? new Knowledge(knowledge.Points, knowledge.LifetimePoints, knowledge.Databanks, knowledge.NodeUses, knowledge.Memory, knowledge.Lore)
        : null;

    public void Save(CharacterUid character, Knowledge knowledge) => _saved[character] = knowledge;

    public void Delete(CharacterUid character) => _saved.Remove(character);
}
