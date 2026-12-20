using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Ships;

public interface IHullDesignRepository
{
    /// <summary>Returns null for a character that has not changed any design yet.</summary>
    HullDesigns? Find(CharacterUid character);

    void Save(CharacterUid character, HullDesigns designs);

    void Delete(CharacterUid character);
}
