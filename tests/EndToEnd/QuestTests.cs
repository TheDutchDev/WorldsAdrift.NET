using Bossa.Travellers.Player;
using WorldsAdrift.TestClient;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.EndToEnd;

public sealed class QuestTests : IDisposable
{
    /// <summary>The original map begins on the island for new players, where the tutorial takes place.</summary>
    private readonly RunningServer _server = new(hasWholeWorld: true);

    [Fact]
    public async Task The_tutorial_goes_on_where_the_player_left_it()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using (WorldClient before = _server.EnterWorld(visit))
        {
            EntityId player = before.WaitForEntity("Traveller");
            before.WaitForAuthority<PlayerQuestState>(player);
            before.Send(player, new PlayerQuestState.Update { runningQuests = new([new Quest(100, 0), new Quest(7, 3)]) });
            before.Send(player, new PlayerQuestState.Update { completedQuests = new([100]), runningQuests = new([new Quest(7, 4)]) });
            before.Send(player, new PlayerQuestState.Update { runningQuests = new([new Quest(7, 5)]) });
            before.ProcessFor(TimeSpan.FromSeconds(0.5));
        }

        using WorldClient after = _server.EnterWorld(visit);
        var quests = (PlayerQuestState.Data)after.WaitForComponent<PlayerQuestState>(after.WaitForEntity("Traveller"));

        Assert.Equal([new Quest(7, 5)], quests.Value.runningQuests);
        Assert.Equal([100], quests.Value.completedQuests);
    }

    public void Dispose() => _server.Dispose();
}
