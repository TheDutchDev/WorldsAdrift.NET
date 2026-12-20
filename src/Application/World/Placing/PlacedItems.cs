using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Placing;

/// <summary>What players have put down on the island. It is still there after a restart.</summary>
public sealed class PlacedItems(GameWorld world, WorldStage stage, IPlacedItemRepository repository)
    : IEventHandler<WorldStarted>, IEventHandler<ContentsChanged>, IEventHandler<EntityRemoved>
{
    private readonly Dictionary<EntityId, PlacedEntity> _placed = [];

    public void Add(PlacedItem item)
    {
        Show(item);
        Save();
    }

    public void Save() => repository.Save(world.Island.Prefab, _placed.Values.Select(entity => entity.ToPlacedItem()));

    public void Handle(WorldStarted @event)
    {
        foreach (PlacedItem item in repository.Load(world.Island.Prefab))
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

    private void Show(PlacedItem item)
    {
        PlacedEntity entity = stage.Add(item.ToEntity);
        _placed.Add(entity.Id, entity);
    }
}
