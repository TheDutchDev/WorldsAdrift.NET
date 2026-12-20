using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Persistence;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonCharacterRosterRepositoryTests : IDisposable
{
    private static readonly AccountId Account = new("76561198000000000");

    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    [Fact]
    public void An_unknown_account_has_no_roster() => Assert.Null(new JsonCharacterRosterRepository(_file).Find(Account));

    [Fact]
    public void A_saved_roster_survives_a_restart()
    {
        CharacterRoster roster = CharacterRoster.Empty(Account, unlockedSlots: 3);
        Character character = roster.ReserveSlot();
        CharacterAppearance appearance = new("""{"Head":{"Id":"hair_dreads"}}""", """{"HairColor":{"r":0.5}}""");
        roster.Save(character.Uid, new CharacterDetails("Ayla", "local", appearance, IsMale: true, SeenIntro: true, SkippedTutorial: true));
        new JsonCharacterRosterRepository(_file).Save(roster);

        CharacterRoster? restored = new JsonCharacterRosterRepository(_file).Find(Account);

        Assert.NotNull(restored);
        Assert.Equal(3, restored.UnlockedSlots);
        Character restoredCharacter = Assert.Single(restored.Characters);
        Assert.Equal(character.Uid, restoredCharacter.Uid);
        Assert.Equal(character.Details, restoredCharacter.Details);
    }

    [Fact]
    public void Names_are_taken_across_accounts_regardless_of_case()
    {
        JsonCharacterRosterRepository repository = new(_file);
        CharacterRoster roster = CharacterRoster.Empty(Account, unlockedSlots: 3);
        Character character = roster.ReserveSlot();
        roster.ReserveName(character.Uid, "Ayla");
        repository.Save(roster);

        Assert.Equal(character.Uid, repository.FindOwnerOfName("AYLA"));
        Assert.Null(repository.FindOwnerOfName("Other"));
    }

    public void Dispose() => File.Delete(_file);
}
