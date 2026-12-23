using Bossa.Travellers.Items;
using Bossa.Travellers.Turrets;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class TurretTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((TurretEntity turret) => TurretProtocol.StateOf(turret));
        catalog.Add((TurretEntity _) => new ProjectileIslandTurretFSIMState.Data());
        catalog.Add((TurretEntity turret) => new IslandTurretState.Data(turret.Island.Id.ToGame()));
        catalog.Add((TurretEntity turret) => new ItemHealthState.Data(
            turret.Condition.Left, turret.Condition.Most, VulnerabilityState.Vulnerable, disableRepair: true));
        catalog.Add((TurretEntity turret) => new ItemHealthNormalizedState.Data(turret.Condition.Share));
    }
}
