using System.Threading.Channels;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.Host.World;

/// <summary>Publishes all world events from one loop, so the world's state needs no locks.</summary>
internal sealed class WorldEventQueue(IEventBus events, ILogger<WorldEventQueue> logger) : BackgroundService, IWorldEventQueue
{
    private readonly Channel<Action> _pending = Channel.CreateUnbounded<Action>(new UnboundedChannelOptions { SingleReader = true });

    public void Enqueue<TEvent>(TEvent @event) where TEvent : notnull => _pending.Writer.TryWrite(() => events.Publish(@event));

    public void EnqueueAfter<TEvent>(TimeSpan delay, TEvent @event) where TEvent : notnull =>
        Task.Delay(delay).ContinueWith(_ => Enqueue(@event), TaskScheduler.Default);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (Action publish in _pending.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                publish();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "A world event could not be handled.");
            }
        }
    }
}
