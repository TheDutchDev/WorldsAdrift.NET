using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeEventQueue : IWorldEventQueue
{
    public List<(TimeSpan Delay, object Event)> Delayed { get; } = [];

    public void Enqueue<TEvent>(TEvent @event) where TEvent : notnull => EnqueueAfter(TimeSpan.Zero, @event);

    public void EnqueueAfter<TEvent>(TimeSpan delay, TEvent @event) where TEvent : notnull => Delayed.Add((delay, @event));

    /// <summary>Handles all waiting events of one kind.</summary>
    public void RunAll<TEvent>(IEventBus events) where TEvent : notnull
    {
        List<TEvent> due = [.. Delayed.Select(delayed => delayed.Event).OfType<TEvent>()];
        Delayed.RemoveAll(delayed => delayed.Event is TEvent);
        due.ForEach(events.Publish);
    }
}
