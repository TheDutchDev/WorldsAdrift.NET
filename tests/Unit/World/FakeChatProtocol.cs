using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeChatProtocol : IChatProtocol
{
    /// <summary>What the next command says.</summary>
    public ChatMessage? Message { get; set; }

    public ChatMessage? ReadMessage(ComponentPayload command) => Message;

    public ComponentPayload Confirm() => new(new ComponentId(9001), []);

    public ComponentPayload Deliver(ChatMessage message, PlayerEntity speaker) => new(new ComponentId(9002), []);

    public ComponentPayload Deliver(ChatMessage message, string speaker) => new(new ComponentId(9002), []);
}
