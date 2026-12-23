using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Starts the teleporter on Haven when somebody stands in it, and takes everyone along who is there at the end.</summary>
public sealed class RunHavenTeleporter(
    GameWorld world, WorldSessions sessions, WorldStage stage, IHavenProtocol protocol, Arrivals arrivals, Ferry ferry)
    : IEventHandler<SecondPassed>
{
    public void Handle(SecondPassed @event)
    {
        foreach (HavenTeleporterEntity teleporter in world.Entities.OfType<HavenTeleporterEntity>().ToList())
        {
            PlayerSession[] riders = [.. sessions.All.Where(session => teleporter.Carries(session.Player))];
            if (teleporter.Countdown is { } countdown)
            {
                Continue(teleporter, countdown - @event.Elapsed, riders);
            }
            else if (riders.Length > 0)
            {
                teleporter.Countdown = HavenTeleporterEntity.WarmUp;
                stage.Update(teleporter, protocol.StartTeleporter());
            }
        }
    }

    private void Continue(HavenTeleporterEntity teleporter, TimeSpan remaining, PlayerSession[] riders)
    {
        if (remaining > TimeSpan.Zero)
        {
            teleporter.Countdown = remaining;
            stage.Update(teleporter, protocol.DescribeCountdown(remaining));
            return;
        }

        teleporter.Countdown = null;
        foreach (PlayerSession rider in riders)
        {
            rider.Player.HasLeftHaven = true;
            stage.Update(rider.Player, protocol.Describe(rider.Player));
            ferry.Take(rider, arrivals.Beyond());
        }
    }
}
