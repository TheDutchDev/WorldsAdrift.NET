using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Placing;

/// <summary>What players have put down. It is still there after a restart.</summary>
public sealed class PlacedItems(WorldStage stage, IPlacedItemRepository repository, IEventBus events)
    : IEventHandler<WorldStarted>, IEventHandler<ContentsChanged>, IEventHandler<EntityRemoved>, IEventHandler<ConditionChanged>
{
    private readonly Dictionary<EntityId, PlacedEntity> _placed = [];

    public void Add(PlacedItem item)
    {
        Show(item);
        Save();
    }

    public void Save() => repository.Save(_placed.Values.Select(entity => entity.ToPlacedItem()));

    public void Handle(WorldStarted @event)
    {
        foreach (PlacedItem item in repository.Load())
        {
            Show(item);
        }
    }

    public void Handle(ContentsChanged @event)
    {
        if (_placed.ContainsKey(@event.Container.Id))
        {
            Save();
        }
    }

    public void Handle(EntityRemoved @event)
    {
        if (_placed.Remove(@event.Entity))
        {
            Save();
        }
    }

    /// <summary>A tower is damaged too often to save every time.</summary>
    public void Handle(ConditionChanged @event)
    {
        if (@event.Entity is ShipyardEntity)
        {
            Save();
        }
    }

    private void Show(PlacedItem item)
    {
        PlacedEntity entity = stage.Add(item.ToEntity);
        _placed.Add(entity.Id, entity);
        events.Publish(new ItemPlaced(entity));
    }
}
