using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeNoteRepository : INoteRepository
{
    public Dictionary<CharacterUid, IReadOnlyDictionary<string, string>> Saved { get; } = [];

    public IReadOnlyDictionary<string, string>? Find(CharacterUid character) => Saved.GetValueOrDefault(character);

    public void Save(CharacterUid character, IReadOnlyDictionary<string, string> notes) => Saved[character] = notes;

    public void Delete(CharacterUid character) => Saved.Remove(character);
}
