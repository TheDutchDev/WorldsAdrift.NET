using Bossa.Travellers.Physical;
using Bossa.Travellers.Ship;
using Improbable.Math;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class FuelTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((FuelPodEntity _) => new DetachFromParentWhenUnderHealthThresholdState.Data(healthThreshold: 0));
        catalog.AddForPhysics((FuelPodEntity _) => new RigidbodyCollisionReporterState.Data(
            new RollAndDragData(string.Empty, string.Empty, 0, 0, new Vector3f(0, 0, 0), 0, isRoll: false)));
    }
}
