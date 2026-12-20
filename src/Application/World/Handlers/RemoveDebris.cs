using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RemoveDebris(WorldStage stage) : IEventHandler<DebrisDue>
{
    public void Handle(DebrisDue @event) => stage.Remove(@event.Debris);
}
