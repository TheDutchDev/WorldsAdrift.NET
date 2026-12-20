using System.Numerics;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Travelling;

/// <summary>Takes players to another place, and waits there until their client has loaded the ground.</summary>
public sealed class Ferry(WorldStage stage, IHealthProtocol protocol)
{
    public void Take(PlayerSession session, IslandEntity destination)
    {
        PlayerEntity player = session.Player;
        player.BeginJourney();
        player.MoveTo(destination.Arrival, Quaternion.Identity, TimeSpan.Zero);
        stage.LookAround(session);
        stage.Update(player, protocol.Carry(player, destination.Shelter as WorldEntity ?? destination));
    }

    public void Arrive(PlayerSession session)
    {
        session.Player.EndJourney();
        stage.Update(session.Player, protocol.Welcome());
    }
}
