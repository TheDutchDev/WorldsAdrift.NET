using Bossa.Travellers.Items;
using Bossa.Travellers.Territorycontrol;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.GameSchema.Social;
using GameVulnerability = Bossa.Travellers.Items.VulnerabilityState;

namespace WorldsAdrift.GameSchema;

internal sealed class TowerProtocol : ITowerProtocol
{
    /// <summary>The client draws the radar with this many units from the middle to the edge.</summary>
    private const float RadarRadius = 256;

    private const string NoIslandOwner = "Unclaimed";
    private const string NoShipOwner = "No Registered Alliance";

    public static RadarState.Data RadarOf(TowerEntity tower) => new(
        SocialProtocol.Optional(tower.Claim.Name),
        HourOf(tower),
        tower.Claim.AllianceName,
        broadcastCooldownTime: 0);

    public static GameVulnerability VulnerabilityOf(WorldEntity entity) => entity is not TowerEntity tower
        ? GameVulnerability.Vulnerable
        : tower.Vulnerability switch
        {
            Vulnerability.HyperVulnerable => GameVulnerability.HyperVulnerable,
            Vulnerability.Invulnerable => GameVulnerability.Invulnerable,
            _ => GameVulnerability.Vulnerable,
        };

    public TowerRequest? Read(ComponentPayload command) => command.Id.Value != RadarState.ComponentId
        ? null
        : CommandCodec.DeserializeRequest(command) switch
        {
            RadarState.Commands.RadarRequest.Request => new TowerRequest(TowerRequestKind.Scan),
            RadarState.Commands.GetLeaderboard.Request => new TowerRequest(TowerRequestKind.Rank),
            RadarState.Commands.SetName.Request request => new TowerRequest(TowerRequestKind.Rename, Text: request.Value.name),
            RadarState.Commands.SetVulnerabilityHour.Request request =>
                new TowerRequest(TowerRequestKind.Schedule, Hour: (int)request.Value.vulnerabilityHour),
            RadarState.Commands.TerritoryBroadcast.Request request => new TowerRequest(TowerRequestKind.Broadcast, Text: request.Value.message),
            _ => null,
        };

    public ComponentPayload AnswerScan(IReadOnlyList<RadarEcho> echoes)
    {
        System.Collections.Generic.List<string> names = [.. echoes.SelectMany(NamesOn).Distinct()];
        return CommandCodec.ResponseOf(new RadarState.Commands.RadarRequest.Response(
            [.. names],
            [.. echoes.Select(echo => new RadarResult(
                echo.Entity.ToGame(),
                Scale(echo.Distance.X),
                Scale(echo.Distance.Z),
                TypeOf(echo.Kind),
                [.. NamesOn(echo).Select(name => (uint)names.IndexOf(name))]))]));
    }

    public ComponentPayload AnswerRank(IReadOnlyDictionary<string, int> islands) => CommandCodec.ResponseOf(
        new RadarState.Commands.GetLeaderboard.Response(
            new LeaderboardResponse([.. islands.Select(entry => new LeaderboardEntry(entry.Key, (uint)entry.Value))])));

    public ComponentPayload Answer(TowerRequestKind kind, string? problem)
    {
        Option<string> error = SocialProtocol.Optional(problem);
        return kind switch
        {
            TowerRequestKind.Rename => CommandCodec.ResponseOf(new RadarState.Commands.SetName.Response(new SetNameResponse(error))),
            TowerRequestKind.Schedule =>
                CommandCodec.ResponseOf(new RadarState.Commands.SetVulnerabilityHour.Response(new SetVulnerabilityHourResponse(error))),
            TowerRequestKind.Broadcast =>
                CommandCodec.ResponseOf(new RadarState.Commands.TerritoryBroadcast.Response(new TerritoryBroadcastResponse(error))),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "This has an answer of its own."),
        };
    }

    public IReadOnlyList<ComponentPayload> Describe(TowerEntity tower) =>
    [
        Payload.Of(new RadarState.Update()
            .SetIslandName(SocialProtocol.Optional(tower.Claim.Name))
            .SetVulnerabilityHour(HourOf(tower))),
        Payload.Of(new ItemHealthState.Update().SetVulnerabilityState(VulnerabilityOf(tower))),
    ];

    private static Option<uint> HourOf(TowerEntity tower) =>
        tower.Claim.VulnerableFrom is { } hour ? new Option<uint>((uint)hour) : new Option<uint>();

    private static IReadOnlyList<string> NamesOn(RadarEcho echo) => echo switch
    {
        { Alliances.Count: > 0 } => echo.Alliances,
        { Kind: EchoKind.Island } => [NoIslandOwner],
        _ => [NoShipOwner],
    };

    private static int Scale(float metres) => (int)MathF.Round(metres * RadarRadius / TowerEntity.Range);

    private static ShipRadarResultType TypeOf(EchoKind kind) => kind switch
    {
        EchoKind.LightShip => ShipRadarResultType.Light,
        EchoKind.MediumShip => ShipRadarResultType.Medium,
        EchoKind.HeavyShip => ShipRadarResultType.Heavy,
        _ => ShipRadarResultType.Tower,
    };
}
