using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Broken turrets stay where they are. The next lightning from below repairs them.</summary>
public sealed class RebuildTurret(WorldStage stage, ITurretProtocol protocol, IConditionProtocol conditions, IslandRenewal renewal)
    : IEventHandler<TurretBroken>, IEventHandler<TurretDue>
{
    public void Handle(TurretBroken @event)
    {
        TurretEntity turret = @event.Turret;
        turret.Break();
        stage.Update(turret, protocol.DescribeMood(turret));
        renewal.Await(turret.Position, new TurretDue(turret));
    }

    public void Handle(TurretDue @event)
    {
        TurretEntity turret = @event.Turret;
        turret.Rebuild();
        stage.Update(turret, conditions.Describe(turret, turret.Condition));
        stage.Update(turret, protocol.DescribeMood(turret));
    }
}
