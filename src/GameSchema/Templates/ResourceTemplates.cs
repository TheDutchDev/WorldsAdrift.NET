using Bossa.Travellers.Blight;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Items;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Salvaging;
using Improbable.Collections;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What can be gathered.</summary>
internal sealed class ResourceTemplates : IComponentTemplates
{
    private const float ReachInMetres = 3;
    private const int ScrapShapes = 8;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddMaterials(catalog);
        AddMetalDeposits(catalog);
    }

    private static void AddMaterials(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ResourceEntity resource) => new SalvageAndRepairState.Data(
            itemTypeId: resource.Material.Type.Id,
            salvageDamagePerPeriod: 1,
            repairAmountPerPeriod: 0,
            repairToSalvageRatio: 0,
            period: 1,
            isRepairable: false,
            isSalvageable: true,
            isSalvageableStatus: string.Empty,
            originalMaterials: [new SlottedMaterial(0, ToGame(resource.Material), amount: 1, new Option<RawMaterial>())],
            destroyOnSalvageComplete: true,
            salvageRatio: 1,
            casingQuality: new Option<float>()));
        catalog.Add((ResourceEntity resource) => HealthOf(resource));
        catalog.Add((ResourceEntity _) => new TrackedEntityLoadState.Data(timeOfDeath: new Option<long>()));
        catalog.Add((ResourceEntity resource) => new InteractiveState.Data(
            available: resource is IPickUp,
            inUseBy: NoEntity.Id,
            interactions:
            [
                new InteractionEntry(
                    InteractVerb.PickUp,
                    ReachInMetres,
                    lockOnUse: false,
                    activatedByItem: string.Empty,
                    description: string.Empty,
                    lockedDescription: string.Empty,
                    exclusiveUse: false,
                    timeToUse: 0),
            ],
            syncSchematics: false));
        catalog.Add((DepositPieceEntity piece) => LodgingOf(piece));
        catalog.Add((FuelPodEntity pod) => LodgingOf(pod));
    }

    private static void AddMetalDeposits(ComponentTemplateCatalog catalog)
    {
        catalog.Add((MetalDepositEntity deposit) => new MetalDepositState.Data(deposit.Variant, coreId: deposit.Id.ToGame()));
        catalog.Add((MetalDepositEntity deposit) => new MetalRockCoreState.Data(
            depositId: deposit.Id.ToGame(), attachedEntities: [], islandId: NoEntity.Id, isDestroyed: false));
        catalog.Add((MetalDepositEntity deposit) => new MetalRockCrustState.Data(
            coreId: deposit.Id.ToGame(), depositId: deposit.Id.ToGame(), shotPoints: [], exploded: false));
        catalog.Add((MetalScrapEntity scrap) => new MetalRockScrapState.Data(
            scrap.Support.Id.ToGame(), scrap.Slot, scrapTypeIndex: (int)(scrap.Id.Value % ScrapShapes)));
        catalog.Add((AtlasShardEntity shard) => new MetalDepositAtlasShardState.Data(shard.Support.Id.ToGame(), shard.Slot));
    }

    private static LodgeableState.Data LodgingOf(ILodged piece) =>
        new(piece.IsLodged, ownerId: piece.Support.Id.ToGame(), slotName: string.Empty);

    private static ItemHealthState.Data HealthOf(ResourceEntity resource)
    {
        int health = resource is MetalDepositEntity deposit ? deposit.Health : 1;
        int maxHealth = resource is MetalDepositEntity ? MetalDepositEntity.MaxHealth : 1;
        return new ItemHealthState.Data(health, maxHealth, VulnerabilityState.Vulnerable, disableRepair: true);
    }

    private static RawMaterial ToGame(Material material) => new(material.Type.Id, material.Quality, material.Type.Category, meta: []);
}
