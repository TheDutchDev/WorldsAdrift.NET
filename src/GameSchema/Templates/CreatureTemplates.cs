using Bossa.Travellers.Biomes;
using Bossa.Travellers.Creatures;
using Bossa.Travellers.Creatures.Conducts;
using Bossa.Travellers.Creatures.Variants;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.GameSchema.Creatures;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class CreatureTemplates : IComponentTemplates
{
    private const int SecondsToGrow = 3600;
    private const int SecondsToLive = 36_000;
    private const float Mass = 6;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((CreatureEntity creature) => CreatureProtocol.HealthOf(creature));
        catalog.Add((CreatureEntity creature) => CreatureProtocol.ConductOf(creature));
        catalog.Add((CreatureEntity creature) => CreatureProtocol.AnimationOf(creature));
        catalog.Add((CreatureEntity creature) => new MortalityState.Data(
            isDead: !creature.IsAlive, timeOfDeath: 0, causeOfDeath: string.Empty, dieImmediately: false, activeConductOnDeath: string.Empty));
        catalog.Add((CreatureEntity creature) => new AgeState.Data(
            secondsOld: (int)(creature.Maturity * SecondsToGrow),
            secondsTillFullyGrown: SecondsToGrow,
            secondsTillNaturalDeath: SecondsToLive,
            maxMass: Mass,
            minMass: Mass));
        catalog.Add((CreatureEntity _) => new TirednessState.Data(isResting: false));
        catalog.Add((CreatureEntity creature) => new GenderState.Data(
            creature.IsMale ? GenderStateData.GenderType.Male : GenderStateData.GenderType.Female));
        catalog.Add((CreatureEntity creature) => ConditionStates.Salvageable(new ItemStack(creature.Meat)));
        catalog.Add((CreatureEntity _) => ConditionStates.New);
        catalog.Add((CreatureEntity _) => ConditionStates.Lasting);
        AddLooks(catalog);
    }

    private static void AddLooks(ComponentTemplateCatalog catalog)
    {
        catalog.Add((CreatureEntity creature) => creature.Species.Habitat == Habitat.Sky
            ? new MantaRayVariantState.Data(MantaRayVariantType.ARROWTAIL, BiomeType.Biome1)
            : null);
        catalog.Add((CreatureEntity creature) => creature.Species.Habitat == Habitat.Trees
            ? new BeetleVariantState.Data(BeetleVariantType.Grass, BiomeType.Biome1)
            : null);
        catalog.Add((CreatureEntity creature) => creature.Species.Habitat == Habitat.Trees
            ? new ThreatsState.Data(threats: [], threatDetectionRadius: 0)
            : null);
    }
}
