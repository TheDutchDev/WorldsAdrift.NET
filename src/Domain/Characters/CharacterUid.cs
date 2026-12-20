namespace WorldsAdrift.Domain.Characters;

public readonly record struct CharacterUid(string Value)
{
    public static CharacterUid New() => new(Guid.NewGuid().ToString());
}
