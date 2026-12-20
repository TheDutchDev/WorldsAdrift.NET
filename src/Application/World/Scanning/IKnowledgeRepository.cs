using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Scanning;

public interface IKnowledgeRepository
{
    Knowledge? Find(CharacterUid character);

    void Save(CharacterUid character, Knowledge knowledge);

    void Delete(CharacterUid character);
}
