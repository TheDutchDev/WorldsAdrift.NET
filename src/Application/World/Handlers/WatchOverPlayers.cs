using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets wounds heal, and gives up players who fell out of the world.</summary>
public sealed class WatchOverPlayers(WorldSessions sessions, WorldStage stage, IHealthProtocol protocol, Infirmary infirmary)
    : IEventHandler<PhysicsDue>
{
    /// <summary>In metres. Far below the lowest island. A guess.</summary>
    private const double LowestFall = -1_000;

    public void Handle(PhysicsDue @event)
    {
        foreach (PlayerSession session in sessions.All)
        {
            Heal(session.Player, @event.Elapsed);
            if (session.Player.Position.Y < LowestFall)
            {
                infirmary.Harm(session, Health.Full);
            }
        }
    }

    private void Heal(PlayerEntity player, TimeSpan elapsed)
    {
        int before = player.Health.Points;
        player.Health.Recover(elapsed);
        if (player.Health.Points != before)
        {
            stage.Update(player, protocol.Describe(player.Health));
        }
    }
}
