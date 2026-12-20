using Bossa.Travellers.Blight;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Items;
using Bossa.Travellers.Materials;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What can be gathered.</summary>
internal sealed class ResourceTemplates : IComponentTemplates
{
    private const float ReachInMetres = 3;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddMaterials(catalog);
        AddMetalDeposits(catalog);
    }

    private static void AddMaterials(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ResourceEntity resource) => ConditionStates.Salvageable(resource.Material.Amount(1)));
        catalog.Add((ResourceEntity resource) => HealthOf(resource));
        catalog.Add((ResourceEntity _) => ConditionStates.Lasting);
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
        catalog.Add((MetalDepositEntity deposit) => new MetalDepositState.Data(deposit.Shape.Variant, coreId: deposit.Id.ToGame()));
        catalog.Add((MetalDepositEntity deposit) => new MetalRockCoreState.Data(
            depositId: deposit.Id.ToGame(), attachedEntities: [], islandId: NoEntity.Id, isDestroyed: false));
        catalog.Add((MetalDepositEntity deposit) => new MetalRockCrustState.Data(
            coreId: deposit.Id.ToGame(), depositId: deposit.Id.ToGame(), shotPoints: [], exploded: false));
        catalog.Add((MetalScrapEntity scrap) => new MetalRockScrapState.Data(
            scrap.Support.Id.ToGame(), scrap.Slot, scrapTypeIndex: scrap.Look));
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
}
