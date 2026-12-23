using System.Numerics;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Travelling;

/// <summary>
/// Takes players to another place, and waits there until their client has loaded the ground. After a death, the client only takes
/// its loading screen away when the player becomes active again.
/// </summary>
public sealed class Ferry(WorldStage stage, IHealthProtocol protocol, ILoadingProtocol loading)
{
    public void Take(PlayerSession session, IslandEntity destination)
    {
        PlayerEntity player = session.Player;
        player.LetGo();
        player.MoveTo(destination.Arrival, Quaternion.Identity, TimeSpan.Zero);
        Carry(session, destination.Shelter as WorldEntity ?? destination);
    }

    /// <summary>The ship carries the player along until the client is done.</summary>
    public void TakeAboard(PlayerSession session, ReviverEntity reviver)
    {
        ShipEntity ship = reviver.Attachment?.Ship ?? throw new ArgumentException("It is not on a ship.", nameof(reviver));
        session.Player.Board(ship, reviver.Arrival);
        Carry(session, ship);
    }

    public void Arrive(PlayerSession session)
    {
        PlayerEntity player = session.Player;
        player.EndJourney();
        stage.Update(player, protocol.Welcome());
        stage.Update(player, loading.Begin());
        if (player is { Footing: not null, Using: null })
        {
            player.CountJourney();
            stage.Update(player, protocol.SetFree(player));
        }
    }

    private void Carry(PlayerSession session, WorldEntity ground)
    {
        session.Player.BeginJourney();
        stage.Update(session.Player, loading.Pause());
        stage.LookAround(session);
        stage.Update(session.Player, protocol.Carry(session.Player, ground));
    }
}
