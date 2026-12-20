namespace WorldsAdrift.Application.Events;

public sealed class InProcessEventBus(IServiceProvider services) : IEventBus
{
    public void Publish<TEvent>(TEvent @event) where TEvent : notnull
    {
        var handlers = (IEnumerable<IEventHandler<TEvent>>?)services.GetService(typeof(IEnumerable<IEventHandler<TEvent>>)) ?? [];
        foreach (IEventHandler<TEvent> handler in handlers)
        {
            handler.Handle(@event);
        }
    }
}
