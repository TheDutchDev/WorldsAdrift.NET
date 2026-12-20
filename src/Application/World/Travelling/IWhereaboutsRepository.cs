using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Travelling;

public interface IWhereaboutsRepository
{
    Whereabouts? Find(CharacterUid character);

    void Save(CharacterUid character, Whereabouts whereabouts);

    void Delete(CharacterUid character);
}
