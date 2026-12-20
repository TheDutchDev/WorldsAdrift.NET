using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class SendHeartbeats(WorldSessions sessions, IHeartbeat heartbeat, IClientGateway gateway) : IEventHandler<HeartbeatDue>
{
    public void Handle(HeartbeatDue @event)
    {
        ComponentPayload beat = heartbeat.Next();
        foreach (PlayerSession session in sessions.Players.Where(session => session.HasEntered))
        {
            gateway.UpdateComponent(session.Client, session.Player.Id, beat);
        }
    }
}
