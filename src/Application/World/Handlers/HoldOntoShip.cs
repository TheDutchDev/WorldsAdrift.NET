using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Keeps the one at a helm or gun or on a chair in place, so that a storm cannot throw that player off the ship.</summary>
public sealed class HoldOntoShip(WorldSessions sessions, WorldStage stage, IMovementProtocol protocol)
    : IEventHandler<PlaceOccupied>, IEventHandler<PlaceVacated>, IEventHandler<EntityRemoved>
{
    public void Handle(PlaceOccupied @event)
    {
        if (@event is { Place: HelmEntity or SeatEntity or GunEntity, Purpose: Purpose.Operate }
            && @event.Place is ShipPartEntity { Attachment.Ship: { } ship } part)
        {
            PlayerEntity player = @event.Session.Player;
            if (part.PlaceForUser is { } place)
            {
                player.Board(ship, part.PlaceOnShip.Then(place));
            }
            else
            {
                player.HoldOnto(ship);
            }

            stage.Update(player, protocol.DescribePlace(player));
        }
    }

    public void Handle(PlaceVacated @event)
    {
        PlayerEntity player = @event.Session.Player;
        if (player.Footing is null)
        {
            return;
        }

        if (@event.Place is SeatEntity { Attachment.Ship: { } ship } seat)
        {
            player.Board(ship, seat.PlaceOnShip.Then(SeatEntity.PlaceInFront));
        }

        LetGo(player);
    }

    /// <summary>A ship can also carry someone who just came back to life on it.</summary>
    public void Handle(EntityRemoved @event)
    {
        foreach (PlayerSession session in sessions.All.Where(session => session.Player.Footing?.Ship.Id == @event.Entity))
        {
            LetGo(session.Player);
        }
    }

    private void LetGo(PlayerEntity player)
    {
        player.LetGo();
        stage.Update(player, protocol.DescribePlace(player));
    }
}
