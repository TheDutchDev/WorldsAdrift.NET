using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTowerProtocol : ITowerProtocol
{
    /// <summary>What the next command asks.</summary>
    public TowerRequest? Request { get; set; }

    public IReadOnlyList<RadarEcho> Echoes { get; private set; } = [];

    public IReadOnlyDictionary<string, int> Ranking { get; private set; } = new Dictionary<string, int>();

    public string? Problem { get; private set; }

    public TowerRequest? Read(ComponentPayload command) => Request;

    public ComponentPayload AnswerScan(IReadOnlyList<RadarEcho> echoes)
    {
        Echoes = echoes;
        return new ComponentPayload(new ComponentId(1272), []);
    }

    public ComponentPayload AnswerRank(IReadOnlyDictionary<string, int> islands)
    {
        Ranking = islands;
        return new ComponentPayload(new ComponentId(1272), []);
    }

    public ComponentPayload Answer(TowerRequestKind kind, string? problem)
    {
        Problem = problem;
        return new ComponentPayload(new ComponentId(1272), []);
    }

    public IReadOnlyList<ComponentPayload> Describe(TowerEntity tower) => [new(new ComponentId(1272), [])];
}
