using Bossa.Travellers.Blight;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Items;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Misc;
using Bossa.Travellers.Player;
using Bossa.Travellers.Salvaging;
using Improbable.Collections;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Items;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What players put down, and chests.</summary>
internal sealed class PlacedTemplates(SlottedMaterials materials) : IComponentTemplates
{
    private const int Health = 100;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddUse(catalog);
        AddContents(catalog);
        AddCondition(catalog);
        AddStations(catalog);
        catalog.Add((CampfireEntity _) => new CampfireState.Data(elapsedTime: 0, intensity: 1));
        catalog.Add((CampfireEntity _) => new ProxySchematicEnablerState.Data(
            ProxySchematicEnablerType.Campfire, range: 0, schematicIds: [], isActive: false));
    }

    private static void AddUse(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlacedEntity placed) => Interactions.Of(placed));
        catalog.Add((ChestEntity chest) => Interactions.Of(chest));
    }

    private static void AddContents(ComponentTemplateCatalog catalog)
    {
        catalog.Add((StorageEntity storage) => ContainerContents.Of(storage));
        catalog.Add((ChestEntity chest) => ContainerContents.Of(chest));
    }

    private static void AddCondition(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlacedEntity _) => new ItemHealthState.Data(Health, Health, VulnerabilityState.Vulnerable, disableRepair: false));
        catalog.Add((PlacedEntity _) => new ItemHealthNormalizedState.Data(healthNormalized: 1));
        catalog.Add((PlacedEntity _) => new TrackedEntityLoadState.Data(timeOfDeath: new Option<long>()));
        catalog.Add((PlacedEntity placed) => new SalvageAndRepairState.Data(
            itemTypeId: placed.Item.Type.Id,
            salvageDamagePerPeriod: 1,
            repairAmountPerPeriod: 0,
            repairToSalvageRatio: 0,
            period: 1,
            isRepairable: false,
            isSalvageable: true,
            isSalvageableStatus: string.Empty,
            originalMaterials: [],
            destroyOnSalvageComplete: true,
            salvageRatio: 1,
            casingQuality: new Option<float>()));
    }

    private void AddStations(ComponentTemplateCatalog catalog)
    {
        catalog.Add((StationEntity _) => new CraftingStationGSimState.Data(
            gsimSchematicId: string.Empty, lastCreatedEntityId: NoEntity.Id));
        catalog.Add((StationEntity station) => new CraftingStationClientState.Data(
            clientSchematicId: ClientSchematics.ReferenceTo(station.Workbench?.Schematic),
            schematicOwner: string.Empty,
            slottedMaterials: station.Workbench is { } workbench ? materials.On(workbench) : [],
            ciphers: [],
            itemReadyInSeconds: 0,
            currentWeight: 0,
            predictedStats: new Option<PredictedStatDataExtra>()));
        catalog.Add((CraftingStationEntity _) => new EmptySpaceQueryState.Data(pendingQuery: new Option<EmptySpaceQuery>()));
        catalog.AddForClient((CraftingStationEntity _) => new EmptySpaceReplyState.Data());
    }
}
