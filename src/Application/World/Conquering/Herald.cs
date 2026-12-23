using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Conquering;

/// <summary>Speaks for towers.</summary>
public sealed class Herald(WorldSessions sessions, IChatProtocol protocol, IClientGateway gateway, Random random)
{
    /// <summary>Tells the alliance how its tower is doing.</summary>
    public void Report(TowerEntity tower, string news) => Send(
        protocol.Deliver(Message(ChatChannel.Alliance, $"{tower.Name} {news}"), speaker: "Territory Control Tower"),
        listener => tower.Belongs(listener));

    /// <summary>Lets a member of the alliance speak to everyone near the tower.</summary>
    public void Broadcast(TowerEntity tower, PlayerEntity speaker, string text) => Send(
        protocol.Deliver(Message(ChatChannel.Territory, text), speaker),
        listener => tower.Position.HorizontalDistanceTo(listener.Position) <= TowerEntity.Range);

    private ChatMessage Message(ChatChannel channel, string text) => new(channel, text, random.NextInt64());

    private void Send(ComponentPayload message, Func<PlayerEntity, bool> isMeant)
    {
        foreach (PlayerSession session in sessions.All.Where(session => isMeant(session.Player)))
        {
            gateway.SendCommand(session.Client, session.Player.Id, message);
        }
    }
}
