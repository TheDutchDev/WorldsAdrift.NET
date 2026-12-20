using Bossa.Travellers.Haventeleporter;
using Bossa.Travellers.Player;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class HavenProtocol : IHavenProtocol
{
    public ComponentPayload StartTeleporter() =>
        Payload.Of(new HavenTeleporterState.Update().AddStartedTeleportProcess(new StartedTeleportProcess()));

    public ComponentPayload DescribeCountdown(TimeSpan remaining) =>
        Payload.Of(new HavenTeleporterState.Update().AddUpdateTeleportCountdown(
            new UpdateTeleportCountdown((int)Math.Ceiling(remaining.TotalSeconds))));

    public ComponentPayload Describe(PlayerEntity player) =>
        Payload.Of(new NewPlayerState.Update().SetIsNewPlayer(!player.HasLeftHaven));
}
