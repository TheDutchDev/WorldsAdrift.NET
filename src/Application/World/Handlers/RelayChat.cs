using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Passes a message on to everyone who can hear it, and to the speaker, whose client only then shows it.</summary>
public sealed class RelayChat(WorldSessions sessions, IChatProtocol protocol, IClientGateway gateway) : IEventHandler<CommandReceived>
{
    /// <summary>In metres. The original distances are unknown.</summary>
    private const float VoiceRange = 200;

    private const float ShoutRange = 1000;

    public void Handle(CommandReceived @event)
    {
        if (sessions.Find(@event.Client) is not { } speaker || protocol.ReadMessage(@event.Command) is not { } message)
        {
            return;
        }

        gateway.AnswerCommand(@event.Client, @event.Request, protocol.Confirm());
        ComponentPayload delivery = protocol.Deliver(message, speaker.Player);
        foreach (PlayerSession listener in sessions.All.Where(listener => Hears(listener.Player, speaker.Player, message.Channel)))
        {
            gateway.SendCommand(listener.Client, listener.Player.Id, delivery);
        }
    }

    private static bool Hears(PlayerEntity listener, PlayerEntity speaker, ChatChannel channel)
    {
        float distance = (listener.Position - speaker.Position).Length();
        return listener == speaker || channel switch
        {
            ChatChannel.Local => distance <= VoiceRange,
            ChatChannel.Shout => distance <= ShoutRange,
            ChatChannel.Crew => speaker.Affiliation.SharesCrewWith(listener.Affiliation),
            ChatChannel.Alliance => speaker.Affiliation.SharesAllianceWith(listener.Affiliation),
            _ => false,
        };
    }
}
