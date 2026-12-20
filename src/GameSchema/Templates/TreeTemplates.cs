using Bossa.Travellers.Creatures.Food;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Physical;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class TreeTemplates : IComponentTemplates
{
    private const int SectionHealth = 3;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((TreeEntity tree) => new TreeState.Data(scale: new Vector3d(1, 1, 1), prefabName: tree.Species.Id, respawnTime: 0));
        catalog.AddForPhysics((TreeEntity tree) => new TreeFSimState.Data(
            sectionHealth: [.. Enumerable.Repeat(SectionHealth, tree.Species.Sections)],
            dynamic: tree.IsMovedByPhysics,
            sectionCount: tree.SectionCount,
            sectionMask: tree.Sections,
            resourcePerSection: 1,
            woodType: tree.Species.Wood,
            massPerSection: new Option<float>()));
        catalog.Add((TreeEntity _) => new ReconsumablesState.Data(reconsumables: []));
        catalog.AddForPhysics((TreeEntity _) => new ReconsumablesStateFSIM.Data());
        catalog.AddForPhysics((TreeEntity _) => new RigidbodyCollisionReporterState.Data(
            new RollAndDragData(string.Empty, string.Empty, 0, 0, new Vector3f(0, 0, 0), 0, isRoll: false)));
    }
}
