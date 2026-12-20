using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakePlacingProtocol : IPlacingProtocol
{
    /// <summary>What the next update asks for.</summary>
    public PlaceRequest? Request { get; set; }

    public ComponentPayload Offer(Item item, Placement placement) => new(new ComponentId(1019), [1]);

    public ComponentPayload Withdraw() => new(new ComponentId(1019), [0]);

    public IReadOnlyList<PlaceRequest> Read(ComponentPayload update) => Request is { } request ? [request] : [];
}
