using Bossa.Travellers.Items;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.GameSchema.Items;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>The compasses and chests of the Marauders. For the client they are the same thing.</summary>
internal sealed class TreasureTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((CompassEntity compass) => new AtlasCompassChestState.Data(
            new Option<Coordinates>(compass.Target.ToCoordinates()), timeUntilSelfDestruct: new Option<float>()));
        catalog.Add((TreasureEntity _) => new AtlasCompassChestState.Data(
            target: new Option<Coordinates>(), new Option<float>((float)TreasureEntity.Lifetime.TotalSeconds)));
        catalog.Add((TreasureEntity treasure) => Interactions.Of(treasure));
        catalog.Add((TreasureEntity treasure) => ContainerContents.Of(treasure));
    }
}
