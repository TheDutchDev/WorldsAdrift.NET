using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class CountSeconds(IEventBus events) : IEventHandler<PhysicsDue>
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    private TimeSpan _passed;

    public void Handle(PhysicsDue @event)
    {
        _passed += @event.Elapsed;
        if (_passed >= Second)
        {
            TimeSpan elapsed = _passed;
            _passed = TimeSpan.Zero;
            events.Publish(new SecondPassed(elapsed));
        }
    }
}
