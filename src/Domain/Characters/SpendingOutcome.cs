namespace WorldsAdrift.Domain.Characters;

/// <summary>What happens to a character who wants to buy something in the knowledge tree.</summary>
public enum SpendingOutcome
{
    Success,
    UnknownNode,
    NodeLocked,
    NodeExhausted,
    NotEnoughKnowledge,
    MemoryFull,
}
