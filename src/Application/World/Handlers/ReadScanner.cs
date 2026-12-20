using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ReadScanner(WorldSessions sessions, IScannerProtocol protocol, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Scanner, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (Scan scan in protocol.ReadScans(update))
        {
            if (session.FindEntity(scan.Target) is { } target)
            {
                events.Publish(new EntityScanned(session, target, scan.Point));
            }
        }
    }
}
