using Bossa.Travellers.Biomes;
using Bossa.Travellers.Debugging;
using Bossa.Travellers.Gamedb;
using Bossa.Travellers.Globaldata;
using Bossa.Travellers.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>The size of the world and the climate of its regions.</summary>
internal sealed class GlobalTemplates : IComponentTemplates
{
    private const int EdgeLengthInMetres = 20_000;
    private const int HeightInMetres = 2_000;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((GlobalEntity _) => new WorldBoundsDataState.Data(EdgeLengthInMetres, minHeight: -HeightInMetres, maxHeight: HeightInMetres));
        catalog.Add((GlobalEntity _) => new GlobalBiomeVoronoiCentresState.Data(
            biomes: [new BiomeVoronoiCentre(0, 0, BiomeType.Biome1, CivilizationType.Saborian)], respawnerCounts: [0]));
        catalog.Add((GlobalEntity _) => new DevBiome.Data(devBiomePveOverrides: []));
        catalog.Add((GlobalEntity _) => new GlobalWallDataState.Data(floatValues: []));
        catalog.Add((GlobalEntity _) => new BugFixState.Data(disabledFixes: []));
        catalog.Add((GlobalEntity _) => new GameDBState.Data(clientGamedbVersion: 1, fsimGamedbVersion: 1));
        catalog.Add((GlobalEntity _) => new GlobalKnowledgeGraphDataState.Data(graphJson: "{}"));
    }
}
