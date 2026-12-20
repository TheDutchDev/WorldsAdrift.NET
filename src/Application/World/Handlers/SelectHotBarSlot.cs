using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class SelectHotBarSlot(WorldSessions sessions, IHotBarProtocol protocol, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Interaction, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (protocol.ReadSelectedSlot(update) is { } slot)
        {
            session.Player.SelectedHotBarSlot = slot;
            events.Publish(new HotBarSlotSelected(session));
        }
    }
}
