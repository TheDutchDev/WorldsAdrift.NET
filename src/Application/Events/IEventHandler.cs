namespace WorldsAdrift.Application.Events;

public interface IEventHandler<in TEvent> where TEvent : notnull
{
    void Handle(TEvent @event);
}
