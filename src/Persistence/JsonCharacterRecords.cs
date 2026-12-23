using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence;

/// <summary>One record for each character, in a JSON file.</summary>
public abstract class JsonCharacterRecords<TRecord>(string file) where TRecord : class
{
    private readonly JsonFile<TRecord> _file = new(file);
    private readonly Lock _gate = new();

    public TRecord? Find(CharacterUid character)
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(character.Value);
        }
    }

    public void Save(CharacterUid character, TRecord record)
    {
        lock (_gate)
        {
            _file.Records[character.Value] = record;
            _file.Save();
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
