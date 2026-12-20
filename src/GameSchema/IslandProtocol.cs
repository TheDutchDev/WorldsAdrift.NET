using Bossa.Travellers.Player;
using Bossa.Travellers.World;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Domain.World;
using GameEntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema;

internal sealed class IslandProtocol(ScannedDatabanks databanks) : IIslandProtocol
{
    public static Improbable.Collections.List<IslandDatabank> DatabanksOf(IslandEntity island) => [.. island.Databanks.Select(databank =>
        new IslandDatabank(databank.Id.ToGame(), (island.Position - databank.Position).ToGame()))];

    public static Improbable.Collections.List<GameEntityId> ChambersOf(IslandEntity island) =>
        island.Shelter is RevivalChamberEntity chamber ? [chamber.Id.ToGame()] : [];

    public IReadOnlyList<ComponentPayload> Describe(IslandEntity island) =>
    [
        Payload.Of(new IslandState.Update().SetIslandDatabanks(DatabanksOf(island))),
        Payload.Of(new IslandFabricState.Update().SetAncientRespawnerEntityIds(ChambersOf(island))),
    ];

    public ComponentPayload DescribeDatabanks(PlayerEntity player) =>
        Payload.Of(new PlayerPropertiesState.Update().SetProperties(databanks.PropertiesOf(player)));
}
