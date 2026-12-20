using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.Characters;

public sealed class CharacterRosterTests
{
    private static readonly CharacterAppearance Appearance = new("""{"Head":{"Id":"hair_dreads"}}""", """{"HairColor":{"r":1}}""");

    private readonly CharacterRoster _roster = CharacterRoster.Empty(new AccountId("account"), unlockedSlots: 2);

    [Fact]
    public void Reserving_a_slot_adds_an_unfinished_character()
    {
        Character reserved = _roster.ReserveSlot();

        Assert.False(reserved.IsComplete);
        Assert.Equal([reserved], _roster.Characters);
        Assert.False(_roster.HasMainCharacter);
    }

    [Fact]
    public void Reserving_again_returns_the_unfinished_slot_instead_of_using_another()
    {
        Character first = _roster.ReserveSlot();

        Assert.Same(first, _roster.ReserveSlot());
        Assert.Single(_roster.Characters);
    }

    [Fact]
    public void Reserving_fails_when_every_slot_holds_a_finished_character()
    {
        CompleteCharacter("One");
        CompleteCharacter("Two");

        Assert.Throws<NoFreeCharacterSlotException>(() => _roster.ReserveSlot());
    }

    [Fact]
    public void Saving_completes_the_reserved_character()
    {
        Character character = CompleteCharacter("Ayla");

        Assert.True(character.IsComplete);
        Assert.Equal("Ayla", character.Name);
        Assert.True(_roster.HasMainCharacter);
        Assert.Equal("Ayla", _roster.MainCharacterName);
    }

    [Fact]
    public void Saving_an_unknown_character_fails()
    {
        CharacterDetails details = new("Ayla", "local", Appearance, IsMale: true, SeenIntro: false, SkippedTutorial: false);

        Assert.Throws<CharacterNotFoundException>(() => _roster.Save(new CharacterUid("missing"), details));
    }

    [Fact]
    public void Deleting_frees_the_slot()
    {
        Character character = CompleteCharacter("Ayla");

        _roster.Delete(character.Uid);

        Assert.Empty(_roster.Characters);
        Assert.False(_roster.HasMainCharacter);
    }

    private Character CompleteCharacter(string name)
    {
        Character reserved = _roster.ReserveSlot();
        _roster.Save(reserved.Uid, new CharacterDetails(name, "local", Appearance, IsMale: true, SeenIntro: false, SkippedTutorial: false));
        return reserved;
    }
}
