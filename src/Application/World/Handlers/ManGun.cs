using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets the one who stands behind a gun aim it.</summary>
public sealed class ManGun(WorldStage stage, IGunProtocol protocol) : IEventHandler<PlaceOccupied>, IEventHandler<PlaceVacated>
{
    public void Handle(PlaceOccupied @event)
    {
        if (@event is { Place: GunEntity { Attachment: not null } gun, Purpose: Purpose.Operate })
        {
            gun.Gunner = @event.Session.Player;
            stage.Update(gun, protocol.DescribeAim(gun));
            stage.Update(@event.Session.Player, protocol.DescribeGunner(gun));
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is GunEntity { Gunner: not null } gun)
        {
            gun.Gunner = null;
            stage.Update(@event.Session.Player, protocol.DescribeGunner(gun: null));
            stage.Update(gun, protocol.DescribeAim(gun));
        }
    }
}
