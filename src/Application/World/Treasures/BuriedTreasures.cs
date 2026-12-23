using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Mounted;

namespace WorldsAdrift.Application.World.Treasures;

/// <summary>What the Marauders buried. Their compass turns into the chest when it is put down in the right place.</summary>
public sealed class BuriedTreasures(
    WorldStage stage, TreasureMap map, LootDealer dealer, IInteractionProtocol interactions, IWorldEventQueue queue)
    : IEventHandler<PlaceVacated>, IEventHandler<TreasureLost>
{
    /// <summary>In that time the client lets the chest fade away.</summary>
    private static readonly TimeSpan Fading = TimeSpan.FromSeconds(3);

    /// <param name="item">The compass. It gets its goal when it is put down for the first time.</param>
    /// <param name="mount">Where it is put down.</param>
    public void PutDown(ItemStack item, Mount mount)
    {
        Prefab prefab = new(item.Type.Placement!.Prefab);
        IslandEntity goal = map.GoalOf(item, mount.Position);
        if (mount.Parent is IslandEntity && map.IsAtTreasure(mount.Position, goal))
        {
            Reveal(prefab, new Spot(mount.Position, mount.Rotation), goal.Island);
        }
        else
        {
            ItemStack compass = item with { Treasure = goal.Island.Id };
            stage.Add(id => new CompassEntity(id, prefab, mount, compass, map.PlaceOn(goal)));
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is TreasureEntity { Contents.IsEmpty: true } treasure)
        {
            stage.Update(treasure, interactions.Withdrawn());
            queue.EnqueueAfter(Fading, new TreasureLost(treasure));
        }
    }

    public void Handle(TreasureLost @event)
    {
        if (@event.Treasure.User is not null)
        {
            queue.EnqueueAfter(Fading, @event);
        }
        else if (stage.Contains(@event.Treasure))
        {
            stage.Remove(@event.Treasure);
        }
    }

    private void Reveal(Prefab prefab, Spot spot, Island island)
    {
        TreasureEntity treasure = stage.Add(id => new TreasureEntity(id, prefab, spot, dealer.FillTreasure(island)));
        queue.EnqueueAfter(TreasureEntity.Lifetime, new TreasureLost(treasure));
    }
}
