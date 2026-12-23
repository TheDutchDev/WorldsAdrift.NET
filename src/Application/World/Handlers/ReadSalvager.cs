using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client reports the salvage tool and the repair tool in the same way.</summary>
public sealed class ReadSalvager(WorldSessions sessions, ISalvagerProtocol protocol, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.Salvager, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (SalvagerShot shot in protocol.ReadShots(update))
        {
            if (session.FindEntity(shot.Target) is { } target)
            {
                Publish(session, target, shot);
            }
        }
    }

    private void Publish(PlayerSession session, WorldEntity target, SalvagerShot shot)
    {
        if (session.Player.HasRepairToolInHand)
        {
            events.Publish(new EntityMended(session, target));
        }
        else
        {
            events.Publish(new EntityShot(session, target, shot.Point));
        }
    }
}
