using Bossa.Travellers.Biomes;
using Bossa.Travellers.Debugging;
using Bossa.Travellers.Gamedb;
using Bossa.Travellers.Globaldata;
using Bossa.Travellers.World;
using Improbable.Collections;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>The size of the world, the climate of its regions, and the prices in the knowledge tree.</summary>
internal sealed class GlobalTemplates(IWorldAtlas atlas, GameWorld world, IKnowledgeTree knowledge) : IComponentTemplates
{
    private const int LowestPlace = -1_000;
    private const int HighestPlace = 2_000;

    public static BiomeType BiomeOf(int tier) => (BiomeType)((int)BiomeType.Biome1 + tier - 1);

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((GlobalEntity _) => new WorldBoundsDataState.Data(atlas.EdgeLength, LowestPlace, HighestPlace));
        catalog.Add((GlobalEntity _) => new GlobalBiomeVoronoiCentresState.Data(
            biomes: [.. atlas.Regions.Select(region => new BiomeVoronoiCentre(
                (float)region.Centre.X, (float)region.Centre.Z, BiomeOf(region.Tier), CivilizationOf(region.Culture)))],
            respawnerCounts: [.. atlas.Regions.Select(CountRevivalChambers)]));
        catalog.Add((GlobalEntity _) => new DevBiome.Data(devBiomePveOverrides: []));
        catalog.Add((GlobalEntity _) => new GlobalWallDataState.Data(new Map<string, float>(WallStrengths.All)));
        catalog.Add((GlobalEntity _) => new BugFixState.Data(disabledFixes: []));
        catalog.Add((GlobalEntity _) => new GameDBState.Data(clientGamedbVersion: 1, fsimGamedbVersion: 1));
        catalog.Add((GlobalEntity _) => new GlobalKnowledgeGraphDataState.Data(KnowledgeGraph.Of(knowledge)));
    }

    private static CivilizationType CivilizationOf(Culture culture) =>
        culture == Culture.Kioki ? CivilizationType.Kioki : CivilizationType.Saborian;

    private int CountRevivalChambers(Region region) =>
        atlas.Islands.Count(island => island.HasRevivalChamber && world.RegionOf(island.Position) == region);
}
