using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class SteerShip(WorldSessions sessions, WorldStage stage, IFlightProtocol protocol, Harbour harbour)
    : PlayerRequestHandler(PlayerComponents.Steering, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (session.Player.Using is not HelmEntity { Attachment.Ship: { } ship } helm)
        {
            return;
        }

        Steering steering = protocol.ReadSteering(update, ship.Steering);
        if (steering != ship.Steering)
        {
            ship.Steering = steering;
            stage.Update(ship, protocol.DescribeSteering(ship));
            stage.Update(helm, protocol.DescribeLevers(steering));
        }

        if (steering != Steering.Neutral)
        {
            harbour.Release(ship);
        }
    }
}
