using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Host.World;

internal sealed class WorldStarter(IWorldEventQueue events) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        events.Enqueue(new WorldStarted());
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
