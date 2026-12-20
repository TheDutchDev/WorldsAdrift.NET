using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Travelling;

public interface IHavenProtocol
{
    ComponentPayload StartTeleporter();

    ComponentPayload DescribeCountdown(TimeSpan remaining);

    /// <summary>Tells whether the player is still on the island for new players.</summary>
    ComponentPayload Describe(PlayerEntity player);
}
