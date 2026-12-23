using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Conquering;

/// <summary>Translates between towers and the game's components.</summary>
public interface ITowerProtocol
{
    /// <summary>Returns null when the command is not for a tower.</summary>
    TowerRequest? Read(ComponentPayload command);

    ComponentPayload AnswerScan(IReadOnlyList<RadarEcho> echoes);

    ComponentPayload AnswerRank(IReadOnlyDictionary<string, int> islands);

    /// <param name="kind">What the player asked.</param>
    /// <param name="problem">Why it did not work, or null when it did.</param>
    ComponentPayload Answer(TowerRequestKind kind, string? problem);

    IReadOnlyList<ComponentPayload> Describe(TowerEntity tower);
}
