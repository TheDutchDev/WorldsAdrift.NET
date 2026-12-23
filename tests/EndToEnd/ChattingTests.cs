using Bossa.Travellers.Social;
using Newtonsoft.Json;
using WorldsAdrift.TestClient;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.EndToEnd;

public sealed class ChattingTests : IDisposable
{
    private readonly RunningServer _server = new();

    /// <summary>The speaker's client also shows a message only when the server sends it back.</summary>
    [Fact]
    public async Task Everyone_nearby_sees_a_message_with_the_name_of_the_speaker()
    {
        using WorldClient ayla = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        using WorldClient bram = _server.EnterWorld(await _server.VisitLobby("Bram"));
        EntityId speaker = ayla.WaitForEntity("Traveller");
        bram.WaitForEntity("Traveller");
        List<string> seenByAyla = Listen(ayla);
        List<string> seenByBram = Listen(bram);

        bool isConfirmed = false;
        ayla.OnAnswer<SocialWorkerRelay.Commands.RelayMessage>(() => isConfirmed = true);
        var relay = ((NewChatSpeaker.Data)ayla.WaitForComponent<NewChatSpeaker>(speaker)).Value.relayId;
        string content = JsonConvert.SerializeObject(new { Channel = "local", Message = "Hello", FromName = "Somebody else", Unique = 5, FromId = 1 });
        ayla.Command(relay.Value, new SocialWorkerRelay.Commands.RelayMessage.Request(SocialRelayMessageType.ChatFromClient, content));

        ayla.WaitUntil(() => isConfirmed && seenByAyla.Count > 0, "the message to come back");
        bram.WaitUntil(() => seenByBram.Count > 0, "the message to arrive");
        Assert.Equal("""{"Channel":"local","Message":"Hello","FromName":"Ayla","FromMembershipUid":"","Unique":5,"FromId":""" + speaker.Id + "}", seenByBram.Single());
        Assert.Equal(seenByAyla, seenByBram);
    }

    public void Dispose() => _server.Dispose();

    private static List<string> Listen(WorldClient client)
    {
        List<string> seen = [];
        client.OnCommand<NewChatListener.Commands.ReceiveChat>(command =>
            seen.Add(((NewChatListener.Commands.ReceiveChat.Request)command).Value.content));
        return seen;
    }
}
