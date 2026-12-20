using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence;

public sealed class JsonKnowledgeRepository(string file, ISchematicCatalog schematics, IShipPartCatalog parts) : IKnowledgeRepository
{
    private readonly JsonFile<KnowledgeRecord> _file = new(file);
    private readonly Lock _gate = new();

    public Knowledge? Find(CharacterUid character)
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(character.Value)?.ToKnowledge(schematics, parts);
        }
    }

    public void Save(CharacterUid character, Knowledge knowledge)
    {
        lock (_gate)
        {
            _file.Records[character.Value] = KnowledgeRecord.From(knowledge);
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
