using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ReadInteraction(WorldSessions sessions, IInteractionProtocol protocol, Occupancy occupancy, ShipAccess access, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Interaction, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (protocol.ReadReleased(update))
        {
            occupancy.End(session);
        }

        foreach (EntityUse use in protocol.ReadUsed(update))
        {
            if (session.FindEntity(use.Target) is { } target && access.Allows(session.Player, use, target))
            {
                events.Publish(new EntityUsed(session, target, use.Purpose));
            }
        }

        foreach (EntityId id in protocol.ReadReclaimed(update))
        {
            if (session.FindEntity(id) is { } shipyard)
            {
                events.Publish(new ShipReclaimed(session, shipyard));
            }
        }
    }
}
