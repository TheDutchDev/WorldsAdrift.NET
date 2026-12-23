using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Ships and loose things bump into what players put down.</summary>
public sealed class ObstructWay(IBodyCatalog bodies, IEventBus events) : IEventHandler<ItemPlaced>
{
    public void Handle(ItemPlaced @event) => events.Publish(new ObstacleChanged(@event.Item, bodies.Get(@event.Item.Prefab.Name)));
}
