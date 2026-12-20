using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Persistence;

public sealed class JsonHullDesignRepository(string file) : IHullDesignRepository
{
    private readonly JsonFile<IReadOnlyList<HullRecord>> _file = new(file);
    private readonly Lock _gate = new();

    public HullDesigns? Find(CharacterUid character)
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(character.Value) is { } designs
                ? new HullDesigns(designs.Select(design => design.ToDesign()))
                : null;
        }
    }

    public void Save(CharacterUid character, HullDesigns designs)
    {
        lock (_gate)
        {
            _file.Records[character.Value] = [.. designs.Slots.Select(HullRecord.From)];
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
