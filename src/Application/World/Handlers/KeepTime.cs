using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Tells clients what time it is on the server. They count down and predict with it.</summary>
public sealed class KeepTime(WorldSessions sessions, WorldStage stage, IClockProtocol protocol) : IEventHandler<SecondPassed>
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    private TimeSpan _sinceLast;

    public void Handle(SecondPassed @event)
    {
        _sinceLast += @event.Elapsed;
        if (_sinceLast < Interval)
        {
            return;
        }

        _sinceLast = TimeSpan.Zero;
        foreach (PlayerSession session in sessions.All)
        {
            stage.Update(session.Player, protocol.DescribeTime());
        }
    }
}
