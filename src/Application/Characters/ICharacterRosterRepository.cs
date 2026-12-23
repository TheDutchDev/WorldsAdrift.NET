using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.Characters;

public interface ICharacterRosterRepository
{
    CharacterRoster? Find(AccountId account);

    CharacterUid? FindOwnerOfName(string name);

    string? FindName(CharacterUid character);

    void Save(CharacterRoster roster);
}
