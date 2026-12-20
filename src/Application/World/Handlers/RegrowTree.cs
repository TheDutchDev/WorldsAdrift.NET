using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RegrowTree(WorldStage stage, ITreeProtocol protocol, IEventBus events) : IEventHandler<TreeRegrowthDue>
{
    public void Handle(TreeRegrowthDue @event)
    {
        @event.Tree.Regrow();
        stage.Update(@event.Tree, protocol.Describe(@event.Tree));
        events.Publish(new ObstacleChanged(@event.Tree, @event.Tree.Body));
    }
}
