namespace WorldsAdrift.Domain.Characters;

public sealed class CharacterNotFoundException(CharacterUid uid) : Exception($"Character '{uid.Value}' does not exist.");
