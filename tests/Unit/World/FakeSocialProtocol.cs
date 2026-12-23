using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Socialising;
using WorldsAdrift.Domain.Social;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeSocialProtocol : ISocialProtocol
{
    /// <summary>Whether the next commands ask for the beacon.</summary>
    public bool WantsBeacon { get; set; }

    public IReadOnlyList<ComponentPayload> DescribeAffiliation(PlayerEntity player) => [new(new ComponentId(6925), [])];

    public ComponentPayload Deliver(SocialNews news) => new(new ComponentId(6923), []);

    public bool IsBeaconRequest(ComponentPayload command) => WantsBeacon;

    public ComponentPayload ConfirmBeacon() => new(new ComponentId(9001), []);

    public ComponentPayload DescribeBeacon(PlayerEntity player) => new(new ComponentId(6913), []);
}
