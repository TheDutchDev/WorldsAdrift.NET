namespace WorldsAdrift.Application.World.Chatting;

/// <summary>Who hears a message.</summary>
public enum ChatChannel
{
    Local,
    Shout,
    Crew,
    Alliance,

    /// <summary>Everyone around a tower.</summary>
    Territory,
}
