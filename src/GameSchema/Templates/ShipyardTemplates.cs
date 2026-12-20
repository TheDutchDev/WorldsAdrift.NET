using Bossa.Travellers.Craftingstation;
using Improbable.Collections;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class ShipyardTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ShipyardEntity shipyard) => ShipyardProtocol.StateOf(shipyard));
        catalog.Add((ShipyardEntity shipyard) => ShipyardProtocol.EditorOf(shipyard));
        catalog.Add((ShipyardEntity _) => new ShipBlueprintCraftingState.Data(
            blueprintPrefix: new Option<string>(),
            blueprintId: new Option<string>(),
            schematics: [],
            craftingTime: 0,
            characterSchematics: [],
            isCrafting: false));
    }
}
