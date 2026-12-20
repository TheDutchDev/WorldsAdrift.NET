using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ReadSalvager(WorldSessions sessions, ISalvagerProtocol protocol, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Salvager, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (SalvagerShot shot in protocol.ReadShots(update))
        {
            if (session.FindEntity(shot.Target) is { } target)
            {
                events.Publish(new EntityShot(session, target, shot.Point));
            }
        }
    }
}
