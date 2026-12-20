using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence;

public sealed class JsonWhereaboutsRepository(string file) : IWhereaboutsRepository
{
    private readonly JsonFile<Whereabouts> _file = new(file);
    private readonly Lock _gate = new();

    public Whereabouts? Find(CharacterUid character)
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(character.Value);
        }
    }

    public void Save(CharacterUid character, Whereabouts whereabouts)
    {
        lock (_gate)
        {
            if (_file.Records.GetValueOrDefault(character.Value) != whereabouts)
            {
                _file.Records[character.Value] = whereabouts;
                _file.Save();
            }
        }
    }

    public void Delete(CharacterUid character)
    {
        lock (_gate)
        {
            if (_file.Records.Remove(character.Value))
            {
                _file.Save();
            }
        }
    }
}
