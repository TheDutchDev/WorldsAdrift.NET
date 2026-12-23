using Bossa.Travellers.Alliance;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What only towers have.</summary>
internal sealed class TowerTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((TowerEntity tower) => TowerProtocol.RadarOf(tower));
        catalog.Add((TowerEntity tower) => new OwningAllianceState.Data(new Option<string>(tower.Claim.Alliance)));
        catalog.Add((TowerEntity tower) => new IsTooDamagedToWorkState.Data(tower.Condition.LeastToWork, tower.Condition.IsWorking));
    }
}
