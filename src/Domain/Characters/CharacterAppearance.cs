namespace WorldsAdrift.Domain.Characters;

/// <summary>The look of a character, kept in the client's own JSON. The server only reads the starting clothes from it.</summary>
public sealed record CharacterAppearance(string Cosmetics, string Colors);
