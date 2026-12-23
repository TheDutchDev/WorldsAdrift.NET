using Bossa.Travellers.Player;
using Bossa.Travellers.Territorycontrol;
using Improbable;
using Newtonsoft.Json.Linq;

namespace WorldsAdrift.EndToEnd;

public sealed class TowerTests : IDisposable
{
    private const string Alliance = "The Cardinals";

    private readonly RunningServer _server = new(items: ["territoryControlBeacon"]);

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task An_alliance_claims_an_island_and_names_it()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        await visit.Social.Ask(HttpMethod.Post, "alliance", new JObject { ["name"] = Alliance });
        using WorldClient client = _server.EnterWorld(visit);
        Islander islander = new(client);
        int answers = 0;
        client.OnAnswer<RadarState.Commands.SetName>(() => answers++);
        client.OnAnswer<RadarState.Commands.RadarRequest>(() => answers++);
        client.OnAnswer<RadarState.Commands.GetLeaderboard>(() => answers++);

        EntityId tower = islander.Place("territoryControlBeacon", "TerritoryControlBeacon");
        Assert.Equal(Alliance, RadarOf(client, tower).allianceName.Value);

        client.Command(tower, new RadarState.Commands.SetName.Request("Nest"));
        client.WaitUntil(() => RadarOf(client, tower).islandName is { HasValue: true, Value: "Nest" }, "the new name");
        client.Command(tower, new RadarState.Commands.RadarRequest.Request());
        client.Command(tower, new RadarState.Commands.GetLeaderboard.Request());
        client.WaitUntil(() => answers == 3, "the answers of the tower");
    }

    private static RadarStateData RadarOf(WorldClient client, EntityId tower) =>
        ((RadarState.Data)client.WaitForComponent<RadarState>(tower)).Value;
}
