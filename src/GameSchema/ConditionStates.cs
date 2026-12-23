using Bossa.Travellers.Blight;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Items;
using Bossa.Travellers.Salvaging;
using Improbable.Collections;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema;

/// <summary>The state of things that players can salvage, and that nothing has happened to yet.</summary>
internal static class ConditionStates
{
    /// <summary>Something that players get back as it is. The client fails when something is made of nothing.</summary>
    public static SalvageAndRepairState.Data Salvageable(ItemStack item, bool isRepairable = false) =>
        Salvageable(item.Type.Id, SlottedMaterials.Of([item]), isRepairable: isRepairable);

    public static SalvageAndRepairState.Data Salvageable(
        string itemType, Improbable.Collections.List<SlottedMaterial> materials, bool isSalvageable = true, bool isRepairable = false) => new(
        itemTypeId: itemType,
        salvageDamagePerPeriod: 1,
        repairAmountPerPeriod: 0,
        repairToSalvageRatio: 0,
        period: 1,
        isRepairable: isRepairable,
        isSalvageable: isSalvageable,
        isSalvageableStatus: string.Empty,
        originalMaterials: materials,
        destroyOnSalvageComplete: true,
        salvageRatio: 1,
        casingQuality: new Option<float>());

    public static DeteriorateState.Data New => new(
        timeBecameAtRest: new Option<long>(),
        isDeteriorating: false,
        timeBeganDeterioration: new Option<long>(),
        timeBeganSinking: new Option<long>(),
        deteriorationRatio: 0,
        sunkRatio: 0,
        secondsToMaxDeteriorate: new Option<int>(),
        isParentSinking: false,
        sinkBeforeCleanup: false,
        secondsToStartDeteriorate: new Option<int>());

    /// <summary>The client lets things dissolve that have a time of death.</summary>
    public static TrackedEntityLoadState.Data Lasting => new(timeOfDeath: new Option<long>());
}
