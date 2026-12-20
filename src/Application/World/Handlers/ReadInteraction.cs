using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ReadInteraction(WorldSessions sessions, IInteractionProtocol protocol, Occupancy occupancy, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Interaction, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (protocol.ReadReleased(update))
        {
            occupancy.End(session);
        }

        foreach (EntityId id in protocol.ReadUsed(update))
        {
            if (session.FindEntity(id) is { } target)
            {
                events.Publish(new EntityUsed(session, target));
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
