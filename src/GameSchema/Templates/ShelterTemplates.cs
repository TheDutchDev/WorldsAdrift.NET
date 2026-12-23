using Bossa.Travellers.Ancientrespawners;
using Bossa.Travellers.Biomes;
using Bossa.Travellers.Haventeleporter;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>The places where players appear, and the way out of the island for new players.</summary>
internal sealed class ShelterTemplates : IComponentTemplates
{
    private const int HavenLook = 3;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((RevivalChamberEntity chamber) => new AncientRespawnerState.Data(
            chamber.Look, GlobalTemplates.BiomeOf(chamber.Island.Island.Tier), nearbyPlayers: []));
        catalog.Add((HavenTeleporterEntity _) => new AncientRespawnerState.Data(HavenLook, BiomeType.Biome1, nearbyPlayers: []));
        catalog.Add((HavenTeleporterEntity _) => new HavenTeleporterState.Data());
        catalog.Add((HavenTeleporterEntity _) => Interactions.None);
    }
}
