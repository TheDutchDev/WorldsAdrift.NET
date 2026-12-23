using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence;

public sealed class JsonCharacterRosterRepository(string file) : ICharacterRosterRepository
{
    private readonly JsonFile<RosterRecord> _file = new(file);
    private readonly Lock _gate = new();

    public CharacterRoster? Find(AccountId account)
    {
        lock (_gate)
        {
            return _file.Records.GetValueOrDefault(account.Value)?.ToRoster(account);
        }
    }

    public CharacterUid? FindOwnerOfName(string name)
    {
        lock (_gate)
        {
            CharacterRecord? owner = Find(character => string.Equals(character.Name, name, StringComparison.OrdinalIgnoreCase));
            return owner is null ? null : new CharacterUid(owner.Uid);
        }
    }

    public string? FindName(CharacterUid character)
    {
        lock (_gate)
        {
            return Find(record => record.Uid == character.Value)?.Name;
        }
    }

    public void Save(CharacterRoster roster)
    {
        lock (_gate)
        {
            _file.Records[roster.Account.Value] = RosterRecord.From(roster);
            _file.Save();
        }
    }

    private CharacterRecord? Find(Func<CharacterRecord, bool> matches) =>
        _file.Records.Values.SelectMany(roster => roster.Characters).FirstOrDefault(matches);
}
