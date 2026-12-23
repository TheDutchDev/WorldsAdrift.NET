namespace WorldsAdrift.Domain.Characters;

/// <summary>How far a character is with a quest.</summary>
public sealed record QuestProgress(int Quest, int Step);
