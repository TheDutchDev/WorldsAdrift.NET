using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Warns the alliance of a tower for every tenth that is lost, and lets the tower fall over when hardly anything is left.</summary>
public sealed class ReportTowerDamage(Herald herald, PlacedItems placed, IBodyCatalog bodies, IEventBus events)
    : IEventHandler<ConditionChanged>
{
    private const int Tenths = 10;

    /// <summary>In radians per second. Enough to bring it out of balance.</summary>
    private const float Push = 0.5f;

    public void Handle(ConditionChanged @event)
    {
        if (@event.Entity is not TowerEntity tower)
        {
            return;
        }

        float after = tower.Condition.Share;
        if (CountTenths(after) != CountTenths(@event.Before))
        {
            placed.Save();
        }

        if (CountTenths(after) < CountTenths(@event.Before))
        {
            herald.Report(tower, tower.Condition.IsWorking ? $"has {after:P0} health left!" : "has fallen!");
        }

        if (!tower.Condition.IsWorking && @event.Before >= tower.Condition.LeastToWork)
        {
            BodyMotion fall = BodyMotion.Still(tower.Position, tower.Rotation) with { Spin = Vector3.UnitX * Push };
            events.Publish(new CameLoose(tower.Id, bodies.Get(tower.Prefab.Name), fall));
        }
    }

    private static int CountTenths(float share) => (int)MathF.Ceiling(share * Tenths);
}
