using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class TurnSail(WorldStage stage, IShipDeviceProtocol protocol, Harbour harbour) : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        if (@event.Target is not SailEntity { Attachment.Ship: { } ship } sail)
        {
            return;
        }

        sail.IsUnfurled = !sail.IsUnfurled;
        stage.Update(sail, protocol.Describe(sail));

        // The shipyard holds a ship until someone steers it.
        if (sail.IsUnfurled && ship.Dock is null)
        {
            harbour.Release(ship);
        }
    }
}
