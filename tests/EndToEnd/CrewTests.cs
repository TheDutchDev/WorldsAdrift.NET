using Bossa.Travellers.Alliance;
using Bossa.Travellers.Crew;
using Bossa.Travellers.Social;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WorldsAdrift.TestClient;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.EndToEnd;

public sealed class CrewTests : IDisposable
{
    private readonly RunningServer _server = new();

    [Fact]
    public async Task Players_in_the_world_see_who_joins_their_crew_and_can_talk_to_them()
    {
        LobbyVisit aylasVisit = await _server.VisitLobby("Ayla");
        LobbyVisit bramsVisit = await _server.VisitLobby("Bram");
        (SocialClient ayla, SocialClient bram) = (aylasVisit.Social, bramsVisit.Social);
        using WorldClient aylasGame = _server.EnterWorld(aylasVisit);
        using WorldClient bramsGame = _server.EnterWorld(bramsVisit);
        EntityId aylasPlayer = aylasGame.WaitForEntity("Traveller");
        EntityId bramsPlayer = bramsGame.WaitForEntity("Traveller");
        List<string> news = [];
        List<string> heard = [];
        bramsGame.OnCommand<CrewClientState.Commands.CrewNotification>(command =>
            news.Add(JObject.Parse(((CrewClientState.Commands.CrewNotification.Request)command).Value.message)["eventType"]!.ToString()));
        bramsGame.OnCommand<NewChatListener.Commands.ReceiveChat>(command =>
            heard.Add(((NewChatListener.Commands.ReceiveChat.Request)command).Value.content));

        string crew = (await ayla.Ask(HttpMethod.Post, "crews"))["uid"]!.ToString();
        JToken invite = await ayla.Ask(HttpMethod.Post, "memberships/invite", new JObject { ["targetId"] = crew, ["character"] = bram.Uid });
        await bram.Ask(HttpMethod.Put, $"memberships/invite/accept/{invite["id"]}/{bram.Uid}/local");
        bramsGame.WaitUntil(() => news.Contains("InviteCreated"), "news about the invite");
        bramsGame.WaitUntil(() => CrewOf(bramsGame, bramsPlayer) == crew, "the crew to be known");

        string message = JsonConvert.SerializeObject(new { Channel = "crew", Message = "Ahoy", FromName = "Ayla", Unique = 5, FromId = 1 });
        aylasGame.Command(aylasPlayer, new SocialWorkerRelay.Commands.RelayMessage.Request(SocialRelayMessageType.ChatFromClient, message));
        bramsGame.WaitUntil(() => heard.Count > 0, "the message to the crew");
        Assert.Contains("Ahoy", heard.Single(), StringComparison.Ordinal);

        long started = 0;
        bramsGame.OnUpdate<CrewBeaconNotifier>(update => started = ((CrewBeaconNotifier.Update)update).cooldownStartTime.Value);
        string request = JsonConvert.SerializeObject(new { requestingCharacterEntityId = bramsPlayer.Id });
        bramsGame.Command(
            bramsPlayer, new SocialWorkerRelay.Commands.RelayMessage.Request(SocialRelayMessageType.CrewBeaconTeleportRequest, request));
        bramsGame.WaitUntil(() => started > 0, "the beacon to be used");
    }

    public void Dispose() => _server.Dispose();

    private static string? CrewOf(WorldClient game, EntityId player) =>
        ((AllianceAndCrewWorkerState.Data)game.WaitForComponent<AllianceAndCrewWorkerState>(player)).Value.crewUid is { HasValue: true } crew
            ? crew.Value
            : null;
}
