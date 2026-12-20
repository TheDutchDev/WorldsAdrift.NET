using Bossa.Travellers.Craftingstation;
using Improbable.Collections;
using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>The qualities that the client shows next to a schematic.</summary>
internal static class PredictedStats
{
    public static Option<PredictedStatDataExtra> Of(Schematic? schematic)
    {
        if (schematic is null)
        {
            return new Option<PredictedStatDataExtra>();
        }

        SchematicDescription description = SchematicDescription.Of(schematic);
        Improbable.Collections.List<PredictedStatData> stats =
            [.. description.BaseStats.Select(stat => new PredictedStatData(stat.Key, stat.Value / SchematicDescription.FullStat, modifierNormalized: 0))];
        if (description.BaseHp > 0)
        {
            float resilience = schematic.Design is null ? description.BaseHp : description.BaseHp / SchematicDescription.FullStat;
            stats.Insert(0, new PredictedStatData(SchematicDescription.ResilienceStat, resilience, modifierNormalized: schematic.Design is null ? resilience : 0));
        }

        return new PredictedStatDataExtra(stats, conductivityFinalStat: 0);
    }
}
