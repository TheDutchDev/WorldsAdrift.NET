using Bossa.Travellers.Loot;
using Bossa.Travellers.World;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Social;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class IslandTemplates : IComponentTemplates
{
    private const int FarAway = 3_600_000;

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
            islandDatabanks: IslandProtocol.DatabanksOf(island)));
        catalog.Add((IslandEntity island) => new IslandFabricState.Data(
            maxRespawners: 5,
            respawnersRequired: 0,
            lastFlagValue: 0,
            ancientRespawnerEntityIds: IslandProtocol.ChambersOf(island),
            currentTcbEntity: IslandProtocol.TowerOn(island),
            currentTcbAllianceId: SocialProtocol.Optional(island.Tower?.Claim.Alliance),
            GlobalTemplates.BiomeOf(island.Island.Tier),
            tcEnabled: island.IsContested,
            originalPosition: new Option<Coordinates>(),
            endOfWorldDurationMultiplier: new Option<double>(),
            endOfWorldOutroOffset: new Option<double>()));
        catalog.Add((IslandEntity island) => new IslandLightningTimerState.Data(
            estimatedMilliTillNextLightning: (int?)island.Storm?.UntilStart.TotalMilliseconds ?? FarAway,
            estimatedMilliTillLightningEnd: (int?)island.Storm?.UntilEnd.TotalMilliseconds ?? 0,
            nextLightningTimestamp: 0,
            lightningEndTimestamp: 0,
            isLightningActive: island.Storm is { IsRaging: true },
            generation: 1,
            entitiesToInformOfStormStart: []));
    }
}
