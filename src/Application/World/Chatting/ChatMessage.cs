namespace WorldsAdrift.Application.World.Chatting;

/// <param name="Channel">Who is meant to hear it.</param>
/// <param name="Text">What was said.</param>
/// <param name="Number">Clients show a message with the same number only once.</param>
public sealed record ChatMessage(ChatChannel Channel, string Text, long Number);
