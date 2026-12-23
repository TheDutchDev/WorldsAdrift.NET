using WorldsAdrift.Domain.Social;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Socialising;

public interface ISocialProtocol
{
    /// <summary>Tells everyone where the player belongs.</summary>
    IReadOnlyList<ComponentPayload> DescribeAffiliation(PlayerEntity player);

    /// <summary>The command that makes a client tell its player the news.</summary>
    ComponentPayload Deliver(SocialNews news);

    /// <summary>Whether the player asks to be taken to the leader of the crew.</summary>
    bool IsBeaconRequest(ComponentPayload command);

    ComponentPayload ConfirmBeacon();

    ComponentPayload DescribeBeacon(PlayerEntity player);
}
