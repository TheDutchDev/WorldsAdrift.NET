using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Chatting;

public interface IChatProtocol
{
    /// <summary>Returns null when the command is not a message that players may send.</summary>
    ChatMessage? ReadMessage(ComponentPayload command);

    /// <summary>The answer to the player who sent it.</summary>
    ComponentPayload Confirm();

    /// <summary>The command that makes a client show the message.</summary>
    ComponentPayload Deliver(ChatMessage message, PlayerEntity speaker);
}
