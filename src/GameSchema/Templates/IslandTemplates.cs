using Bossa.Travellers.Biomes;
using Bossa.Travellers.Loot;
using Bossa.Travellers.World;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.World;
using GameEntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class IslandTemplates : IComponentTemplates
{
    private const int MillisecondsUntilLightning = 50_000;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((IslandEntity island) => new IslandState.Data(
            island.Prefab.Name,
            teleportTarget: island.Position.ToCoordinates(),
            verticalSpeed: 0,
            islandBoundsCenter: new Vector3f(0, 0, 0),
            islandBoundsSize: new Vector3f(100, 100, 100),
            creatorName: new Option<string>(),
            localTurretsChecked: false,
            islandDatabanks: [.. island.Databanks.Select(databank =>
                new IslandDatabank(databank.Id.ToGame(), (island.Position - databank.Position).ToGame()))]));
        catalog.Add((IslandEntity _) => new IslandFabricState.Data(
            maxRespawners: 5,
            respawnersRequired: 0,
            lastFlagValue: 0,
            ancientRespawnerEntityIds: [],
            currentTcbEntity: new Option<GameEntityId>(),
            currentTcbAllianceId: new Option<string>(),
            BiomeType.Biome1,
            tcEnabled: false,
            originalPosition: new Option<Coordinates>(),
            endOfWorldDurationMultiplier: new Option<double>(),
            endOfWorldOutroOffset: new Option<double>()));
        catalog.Add((IslandEntity _) => new IslandLightningTimerState.Data(
            estimatedMilliTillNextLightning: MillisecondsUntilLightning,
            estimatedMilliTillLightningEnd: 0,
            nextLightningTimestamp: 0,
            lightningEndTimestamp: 0,
            isLightningActive: false,
            generation: 1,
            entitiesToInformOfStormStart: []));
    }
}
