using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHullDesignRepository : IHullDesignRepository
{
    public Dictionary<CharacterUid, HullDesigns> Saved { get; } = [];

    public HullDesigns? Find(CharacterUid character) => Saved.GetValueOrDefault(character);

    public void Save(CharacterUid character, HullDesigns designs) => Saved[character] = designs;

    public void Delete(CharacterUid character) => Saved.Remove(character);
}
