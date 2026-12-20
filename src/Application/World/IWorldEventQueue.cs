namespace WorldsAdrift.Application.World;

/// <summary>Accepts world events from any thread. They are published one at a time, in order.</summary>
public interface IWorldEventQueue
{
    void Enqueue<TEvent>(TEvent @event) where TEvent : notnull;

    void EnqueueAfter<TEvent>(TimeSpan delay, TEvent @event) where TEvent : notnull;
}
