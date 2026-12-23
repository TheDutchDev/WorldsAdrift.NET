using System.Text.Json;
using Bossa.Travellers.Social;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class ChatProtocol : IChatProtocol
{
    private static readonly Dictionary<string, ChatChannel> Channels = new()
    {
        ["local"] = ChatChannel.Local,
        ["shout"] = ChatChannel.Shout,
        ["crew"] = ChatChannel.Crew,
        ["alliance"] = ChatChannel.Alliance,
        ["territory_broadcast"] = ChatChannel.Territory,
    };

    public ChatMessage? ReadMessage(ComponentPayload command) =>
        command.Id.Value == SocialWorkerRelay.ComponentId
        && CommandCodec.DeserializeRequest(command) is SocialWorkerRelay.Commands.RelayMessage.Request
        {
            Value: { type: SocialRelayMessageType.ChatFromClient } request,
        }
        && Parse(request.content) is { Message: { } text, Channel: { } name } line
        && Channels.TryGetValue(name, out ChatChannel channel)
            ? new ChatMessage(channel, text, line.Unique)
            : null;

    public ComponentPayload Confirm() =>
        CommandCodec.ResponseOf(new SocialWorkerRelay.Commands.RelayMessage.Response(new Option<string>()));

    /// <summary>The name comes from the server, so that nobody can speak for someone else.</summary>
    public ComponentPayload Deliver(ChatMessage message, PlayerEntity speaker) =>
        Deliver(message, speaker.Character.Name ?? string.Empty, speaker.Id.Value);

    public ComponentPayload Deliver(ChatMessage message, string speaker) => Deliver(message, speaker, speakerId: 0);

    private static ComponentPayload Deliver(ChatMessage message, string speaker, long speakerId)
    {
        ChatLine line = new(
            Channels.Single(channel => channel.Value == message.Channel).Key,
            message.Text,
            speaker,
            FromMembershipUid: string.Empty,
            message.Number,
            speakerId);
        return CommandCodec.RequestOf(
            new NewChatListener.Commands.ReceiveChat.Request(ChatMessageType.DefaultChat, JsonSerializer.Serialize(line)));
    }

    private static ChatLine? Parse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<ChatLine>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
