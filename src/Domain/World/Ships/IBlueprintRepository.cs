using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.World.Ships;

public interface IBlueprintRepository
{
    ShipBlueprints Find(CharacterUid character);

    void Save(CharacterUid character, ShipBlueprints blueprints);

    void Delete(CharacterUid character);
}
