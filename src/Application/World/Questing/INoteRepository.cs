using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Questing;

/// <summary>Keeps the notes that the client makes about a player, by name.</summary>
public interface INoteRepository
{
    IReadOnlyDictionary<string, string>? Find(CharacterUid character);

    void Save(CharacterUid character, IReadOnlyDictionary<string, string> notes);

    void Delete(CharacterUid character);
}
