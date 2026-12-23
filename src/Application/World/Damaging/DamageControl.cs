using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Damaging;

/// <summary>Damages and repairs things, and shows the result.</summary>
public sealed class DamageControl(WorldStage stage, Shipwright shipwright, IConditionProtocol protocol, IShipProtocol ships, IEventBus events)
{
    /// <summary>Does nothing to what cannot be damaged.</summary>
    public void Harm(WorldEntity entity, int damage)
    {
        if (entity.Condition is not { IsDestroyed: false } condition || damage <= 0)
        {
            return;
        }

        bool wasWorking = condition.IsWorking;
        float before = condition.Share;
        condition.Worsen(damage);
        Show(entity, condition, wasWorking, before);
        if (condition.IsDestroyed)
        {
            stage.Update(entity, protocol.DescribeEnd());
            Destroy(entity);
        }
    }

    public void Mend(WorldEntity entity, int repair)
    {
        if (entity.Condition is { IsDestroyed: false } condition)
        {
            bool wasWorking = condition.IsWorking;
            float before = condition.Share;
            condition.Mend(repair);
            Show(entity, condition, wasWorking, before);
            if (condition.Damage == 0)
            {
                events.Publish(new ShipsChanged());
            }
        }
    }

    /// <summary>A broken core does not carry the ship, which its crew has to know.</summary>
    private void Show(WorldEntity entity, Condition condition, bool wasWorking, float before)
    {
        stage.Update(entity, protocol.Describe(entity, condition));
        events.Publish(new ConditionChanged(entity, before));
        if (condition.IsWorking != wasWorking && entity is ShipPartEntity { Attachment.Ship: { } ship })
        {
            stage.Update(ship, ships.Describe(ship));
        }
    }

    private void Destroy(WorldEntity entity)
    {
        switch (entity)
        {
            case ShipEntity ship:
                shipwright.Wreck(ship);
                break;
            case ShipPartEntity part:
                shipwright.Destroy(part);
                break;
            case ShipyardEntity shipyard:
                shipwright.Close(shipyard);
                break;
            case TurretEntity turret:
                events.Publish(new TurretBroken(turret));
                break;
            default:
                stage.Remove(entity);
                break;
        }
    }
}
