using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence;

internal sealed record CharacterRecord(string Uid, string? Name, CharacterDetails? Details)
{
    public static CharacterRecord From(Character character) => new(character.Uid.Value, character.Name, character.Details);

    public Character ToCharacter() => new(new CharacterUid(Uid), Name, Details);
}
