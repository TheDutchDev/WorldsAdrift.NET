using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Remembers what is used up or broken on every island. The next lightning from below brings it all back.</summary>
public sealed class IslandRenewal(GameWorld world, IEventBus events) : IEventHandler<IslandStruck>
{
    private readonly Dictionary<EntityId, List<Action>> _awaited = [];

    /// <param name="place">Where it is.</param>
    /// <param name="due">What to publish when the time is there.</param>
    public void Await<TEvent>(WorldPosition place, TEvent due) where TEvent : notnull
    {
        EntityId island = world.NearestIsland(place).Id;
        if (!_awaited.TryGetValue(island, out List<Action>? renewals))
        {
            _awaited[island] = renewals = [];
        }

        renewals.Add(() => events.Publish(due));
    }

    public void Handle(IslandStruck @event)
    {
        if (_awaited.Remove(@event.Island.Id, out List<Action>? renewals))
        {
            renewals.ForEach(renew => renew());
        }
    }
}
