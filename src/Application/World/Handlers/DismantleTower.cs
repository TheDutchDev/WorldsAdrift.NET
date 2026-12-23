using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>A tower is too large for one hit with the salvage tool. Once it has fallen over, it is like everything else.</summary>
public sealed class DismantleTower(DamageControl damage) : IEventHandler<EntityShot>
{
    public void Handle(EntityShot @event)
    {
        if (@event.Target is TowerEntity { Condition.IsWorking: true } tower)
        {
            damage.Harm(tower, tower.HarmBySalvaging);
        }
    }
}
