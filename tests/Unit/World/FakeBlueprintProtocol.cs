using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeBlueprintProtocol : IBlueprintProtocol
{
    /// <summary>What the player asks next.</summary>
    public BlueprintRequest? Request { get; set; }

    public string? LastProblem { get; private set; }

    public IReadOnlyList<string> LastNames { get; private set; } = [];

    public IReadOnlyList<BlueprintRequest> Read(ComponentPayload request) => Request is { } asked ? [asked] : [];

    public ComponentPayload Answer(IReadOnlyList<string> names, string? problem)
    {
        LastNames = names;
        LastProblem = problem;
        return new ComponentPayload(new ComponentId(1274), []);
    }

    public ComponentPayload Describe(ShipyardEntity shipyard) => new(new ComponentId(1273), []);
}
