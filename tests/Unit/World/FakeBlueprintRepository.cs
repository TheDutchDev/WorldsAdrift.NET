using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeBlueprintRepository : IBlueprintRepository
{
    private readonly Dictionary<CharacterUid, IReadOnlyList<ShipBlueprint>> _saved = [];

    public ShipBlueprints Find(CharacterUid character) => new(_saved.GetValueOrDefault(character));

    public void Save(CharacterUid character, ShipBlueprints blueprints) => _saved[character] = [.. blueprints.All];

    public void Delete(CharacterUid character) => _saved.Remove(character);
}
