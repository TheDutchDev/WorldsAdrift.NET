using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeShipyardProtocol : IShipyardProtocol
{
    /// <summary>What the next update asks for.</summary>
    public HullRequest? Request { get; set; }

    public HullRenaming? Renaming { get; set; }

    public List<bool> Answers { get; } = [];

    public IReadOnlyList<HullRequest> Read(ComponentPayload request) => Request is { } asked ? [asked] : [];

    public IReadOnlyList<HullRenaming> ReadRenamings(ComponentPayload request) => Renaming is { } asked ? [asked] : [];

    public IReadOnlyList<ComponentPayload> Describe(ShipyardEntity shipyard) => [new(new ComponentId(1205), [])];

    public ComponentPayload Answer(PlayerEntity player, HullRequest request, bool isDone) => Answer(isDone, component: 1206);

    public ComponentPayload Answer(HullRenaming renaming, bool isDone) => Answer(isDone, component: 1207);

    public ComponentPayload DescribeDesigns(PlayerEntity player) => new(new ComponentId(1207), []);

    public ComponentPayload DescribeEditing(PlayerEntity player, ShipyardEntity shipyard) => new(new ComponentId(1207), []);

    public ComponentPayload DescribeVisit(ShipyardEntity shipyard) => new(new ComponentId(1219), []);

    private ComponentPayload Answer(bool isDone, uint component)
    {
        Answers.Add(isDone);
        return new ComponentPayload(new ComponentId(component), []);
    }
}
