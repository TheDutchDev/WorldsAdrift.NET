using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Shows players what comes within sight, and hides what they leave behind.</summary>
public sealed class LookAround(WorldSessions sessions, WorldStage stage) : IEventHandler<SecondPassed>
{
    public void Handle(SecondPassed @event)
    {
        foreach (PlayerSession session in sessions.All)
        {
            stage.LookAround(session);
        }
    }
}
