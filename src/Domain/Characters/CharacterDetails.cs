namespace WorldsAdrift.Domain.Characters;

public sealed record CharacterDetails(
    string Name,
    string ServerIdentifier,
    CharacterAppearance Appearance,
    bool IsMale,
    bool SeenIntro,
    bool SkippedTutorial);
