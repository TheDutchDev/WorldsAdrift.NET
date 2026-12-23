using Bossa.Travellers.Loot;
using Bossa.Travellers.Player;
using Bossa.Travellers.World;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;
using WorldsAdrift.GameSchema.Social;
using GameEntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema;

internal sealed class IslandProtocol(PlayerProperties properties) : IIslandProtocol
{
    public static Improbable.Collections.List<IslandDatabank> DatabanksOf(IslandEntity island) => [.. island.Databanks.Select(databank =>
        new IslandDatabank(databank.Id.ToGame(), (island.Position - databank.Position).ToGame()))];

    public static Improbable.Collections.List<GameEntityId> ChambersOf(IslandEntity island) =>
        island.Shelter is RevivalChamberEntity chamber ? [chamber.Id.ToGame()] : [];

    public static Option<GameEntityId> TowerOn(IslandEntity island) =>
        island.Tower is { } tower ? new Option<GameEntityId>(tower.Id.ToGame()) : new Option<GameEntityId>();

    public IReadOnlyList<ComponentPayload> Describe(IslandEntity island) =>
    [
        Payload.Of(new IslandState.Update().SetIslandDatabanks(DatabanksOf(island))),
        Payload.Of(new IslandFabricState.Update()
            .SetAncientRespawnerEntityIds(ChambersOf(island))
            .SetCurrentTcbEntity(TowerOn(island))
            .SetCurrentTcbAllianceId(SocialProtocol.Optional(island.Tower?.Claim.Alliance))),
    ];

    public ComponentPayload DescribeStorm(Understorm storm) => Payload.Of(new IslandLightningTimerState.Update()
        .SetEstimatedMilliTillNextLightning((int)storm.UntilStart.TotalMilliseconds)
        .SetEstimatedMilliTillLightningEnd((int)storm.UntilEnd.TotalMilliseconds)
        .SetIsLightningActive(storm.IsRaging));

    public ComponentPayload DescribeDatabanks(PlayerEntity player) =>
        Payload.Of(new PlayerPropertiesState.Update().SetProperties(properties.Of(player)));
}
