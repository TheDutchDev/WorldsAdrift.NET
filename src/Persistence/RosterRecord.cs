using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence;

internal sealed record RosterRecord(int UnlockedSlots, IReadOnlyList<CharacterRecord> Characters)
{
    public static RosterRecord From(CharacterRoster roster) =>
        new(roster.UnlockedSlots, [.. roster.Characters.Select(CharacterRecord.From)]);

    public CharacterRoster ToRoster(AccountId account) =>
        new(account, UnlockedSlots, Characters.Select(character => character.ToCharacter()));
}
