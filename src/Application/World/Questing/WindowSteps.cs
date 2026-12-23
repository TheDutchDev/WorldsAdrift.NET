using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Questing;

/// <summary>Steps of a quest that take place in a window of the client. The step before them asks the player to open it.</summary>
public sealed record WindowSteps(int Quest, int First, int Last)
{
    public bool Contain(QuestProgress progress) => progress.Quest == Quest && progress.Step >= First && progress.Step <= Last;

    public QuestProgress StepBefore => new(Quest, First - 1);
}
