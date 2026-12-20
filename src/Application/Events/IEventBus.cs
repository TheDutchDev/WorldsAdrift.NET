namespace WorldsAdrift.Application.Events;

/// <summary>Delivers an event to its handlers, in registration order, before returning.</summary>
public interface IEventBus
{
    void Publish<TEvent>(TEvent @event) where TEvent : notnull;
}
