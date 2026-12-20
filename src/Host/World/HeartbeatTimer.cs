using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Host.World;

internal sealed class HeartbeatTimer(IWorldEventQueue events, WorldOptions options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(options.HeartbeatInterval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            events.Enqueue(new HeartbeatDue());
        }
    }
}
