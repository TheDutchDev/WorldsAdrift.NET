using System.Diagnostics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Host.World;

internal sealed class PhysicsTimer(IWorldEventQueue events, PhysicsOptions options, TimeProvider time) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(options.UpdateInterval);
        long last = Stopwatch.GetTimestamp();
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            long now = Stopwatch.GetTimestamp();
            events.Enqueue(new PhysicsDue(Stopwatch.GetElapsedTime(last, now), time.GetUtcNow()));
            last = now;
        }
    }
}
