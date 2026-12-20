namespace WorldsAdrift.Domain.Characters;

public sealed class CharacterNameTakenException(string name) : Exception($"The name '{name}' is already taken.");
