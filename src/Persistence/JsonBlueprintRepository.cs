using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

public sealed class JsonBlueprintRepository(string file, ItemReader items, IShipPartCatalog parts) : IBlueprintRepository
{
    private readonly JsonFile<IReadOnlyList<BlueprintRecord>> _file = new(file);
    private readonly Lock _gate = new();

    public ShipBlueprints Find(CharacterUid character)
    {
        lock (_gate)
        {
            IReadOnlyList<BlueprintRecord> records = _file.Records.GetValueOrDefault(character.Value) ?? [];
            return new ShipBlueprints(records.Select(record => record.ToBlueprint(items, parts)));
        }
    }

    public void Save(CharacterUid character, ShipBlueprints blueprints)
    {
        lock (_gate)
        {
            _file.Records[character.Value] = [.. blueprints.All.Select(BlueprintRecord.From)];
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
