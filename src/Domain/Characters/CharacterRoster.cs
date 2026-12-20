namespace WorldsAdrift.Domain.Characters;

/// <summary>All characters and character slots of one account.</summary>
public sealed class CharacterRoster(AccountId account, int unlockedSlots, IEnumerable<Character> characters)
{
    private readonly List<Character> _characters = [.. characters];

    public AccountId Account { get; } = account;

    public int UnlockedSlots { get; } = unlockedSlots;

    public IReadOnlyList<Character> Characters => _characters;

    public bool HasMainCharacter => MainCharacterName is not null;

    public string? MainCharacterName => _characters.Find(character => character.IsComplete)?.Name;

    public static CharacterRoster Empty(AccountId account, int unlockedSlots) => new(account, unlockedSlots, []);

    public Character ReserveSlot()
    {
        if (_characters.Find(character => !character.IsComplete) is { } unfinished)
        {
            return unfinished;
        }

        if (_characters.Count >= UnlockedSlots)
        {
            throw new NoFreeCharacterSlotException(UnlockedSlots);
        }

        Character reserved = new(CharacterUid.New());
        _characters.Add(reserved);
        return reserved;
    }

    public void ReserveName(CharacterUid uid, string name) => Get(uid).ReserveName(name);

    public void Save(CharacterUid uid, CharacterDetails details) => Get(uid).Complete(details);

    public void Delete(CharacterUid uid) => _characters.Remove(Get(uid));

    public Character Get(CharacterUid uid) =>
        _characters.Find(character => character.Uid == uid) ?? throw new CharacterNotFoundException(uid);
}
