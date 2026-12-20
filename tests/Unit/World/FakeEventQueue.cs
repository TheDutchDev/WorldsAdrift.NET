using WorldsAdrift.Application.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeEventQueue : IWorldEventQueue
{
    public List<(TimeSpan Delay, object Event)> Delayed { get; } = [];

    public void Enqueue<TEvent>(TEvent @event) where TEvent : notnull => EnqueueAfter(TimeSpan.Zero, @event);

    public void EnqueueAfter<TEvent>(TimeSpan delay, TEvent @event) where TEvent : notnull => Delayed.Add((delay, @event));
}
