using WorldsAdrift.Application.Events;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.Characters;

public sealed class CharacterService(ICharacterRosterRepository rosters, CharacterOptions options, IEventBus events)
{
    private readonly Lock _gate = new();

    public CharacterRoster GetRoster(AccountId account) =>
        rosters.Find(account) ?? CharacterRoster.Empty(account, options.UnlockedSlots);

    public CharacterRoster ReserveSlot(AccountId account) => Change(account, roster => roster.ReserveSlot());

    public CharacterRoster ReserveName(AccountId account, CharacterUid uid, string name) => Change(account, roster =>
    {
        RequireFreeName(uid, name);
        roster.ReserveName(uid, name);
    });

    public CharacterRoster Save(AccountId account, CharacterUid uid, CharacterDetails details) => Change(account, roster =>
    {
        RequireFreeName(uid, details.Name);
        roster.Save(uid, details);
    });

    public CharacterRoster Delete(AccountId account, CharacterUid uid)
    {
        CharacterRoster remaining = Change(account, roster => roster.Delete(uid));
        events.Publish(new CharacterDeleted(uid));
        return remaining;
    }

    public Character Get(AccountId account, CharacterUid uid) => GetRoster(account).Get(uid);

    public string? NameOf(CharacterUid character) => rosters.FindName(character);

    public CharacterUid? FindByName(string name) => rosters.FindOwnerOfName(name);

    private void RequireFreeName(CharacterUid uid, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidCharacterNameException();
        }

        if (rosters.FindOwnerOfName(name) is { } owner && owner != uid)
        {
            throw new CharacterNameTakenException(name);
        }
    }

    private CharacterRoster Change(AccountId account, Action<CharacterRoster> change)
    {
        lock (_gate)
        {
            CharacterRoster roster = GetRoster(account);
            change(roster);
            rosters.Save(roster);
            return roster;
        }
    }
}
