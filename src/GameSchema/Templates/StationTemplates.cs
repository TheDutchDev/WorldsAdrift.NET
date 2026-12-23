using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What all places to craft have in common, on the ground and on ships.</summary>
internal sealed class StationTemplates(SlottedMaterials materials) : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((StationEntity _) => Unbuilt);
        catalog.Add((StationEntity station) => StateOf(station));
        catalog.Add((ShipStationEntity _) => Unbuilt);
        catalog.Add((ShipStationEntity station) => StateOf(station));
        catalog.Add((ShipStationEntity _) => new InventoryItemCraftingStationState.Data(
            craftedBy: new Option<Improbable.EntityId>(),
            isReady: false,
            itemTaken: true,
            hasTriedAddingToInventory: false,
            craftedSchematicId: new Option<string>(),
            materialsUsed: []));
    }

    private static CraftingStationGSimState.Data Unbuilt => new(gsimSchematicId: string.Empty, lastCreatedEntityId: NoEntity.Id);

    private CraftingStationClientState.Data StateOf(IStation station) => new(
        clientSchematicId: ClientSchematics.ReferenceTo(station.Workbench?.Schematic),
        schematicOwner: string.Empty,
        slottedMaterials: station.Workbench is { } workbench ? materials.On(workbench) : [],
        ciphers: [],
        itemReadyInSeconds: 0,
        currentWeight: 0,
        predictedStats: new Option<PredictedStatDataExtra>());
}
