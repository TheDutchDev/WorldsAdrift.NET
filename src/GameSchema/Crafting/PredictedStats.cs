using Bossa.Travellers.Craftingstation;
using Improbable.Collections;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>The qualities that the client shows next to a schematic, with what the materials on the workbench add.</summary>
internal static class PredictedStats
{
    public static Option<PredictedStatDataExtra> Of(Workbench workbench)
    {
        if (workbench.Schematic is not { } schematic)
        {
            return new Option<PredictedStatDataExtra>();
        }

        SchematicDescription description = SchematicDescription.Of(schematic);
        Improbable.Collections.List<PredictedStatData> stats = [.. description.BaseStats.Select(stat => Procedural(stat.Key, stat.Value))];
        if (description.BaseHp > 0)
        {
            stats.Insert(0, schematic.Design is null
                ? new PredictedStatData(ShipPart.ResilienceStat, description.BaseHp, description.BaseHp * (1 + BonusOn(ShipPart.ResilienceStat)))
                : Procedural(ShipPart.ResilienceStat, description.BaseHp));
        }

        return new PredictedStatDataExtra(stats, conductivityFinalStat: Cooling() / SchematicDescription.FullStat);

        PredictedStatData Procedural(string stat, float value) => new(
            stat, value / SchematicDescription.FullStat, value * BonusOn(stat) / SchematicDescription.FullStat);

        float BonusOn(string stat) => schematic.Product is ShipPartProduct product ? MaterialEffects.BonusOn(stat, product.Part, workbench.Materials) : 0;

        float Cooling() => schematic.Product is ShipPartProduct product ? MaterialEffects.CoolingOf(product.Part, workbench.Materials) : 0;
    }
}
