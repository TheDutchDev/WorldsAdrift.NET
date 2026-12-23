using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeWhereaboutsRepository : IWhereaboutsRepository
{
    public Dictionary<CharacterUid, Whereabouts> Saved { get; } = [];

    public Whereabouts? Find(CharacterUid character) => Saved.GetValueOrDefault(character);

    public void Save(CharacterUid character, Whereabouts whereabouts) => Saved[character] = whereabouts;

    public void Delete(CharacterUid character) => Saved.Remove(character);
}
