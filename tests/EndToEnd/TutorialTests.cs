using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using WorldsAdrift.TestClient;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.EndToEnd;

public sealed class TutorialTests : IDisposable
{
    private const string Scanner = "scannerTool";
    private const int EveryToolButTheScanner = 26;
    private const int EveryTool = 30;

    private readonly RunningServer _server = new(hasWholeWorld: true, items: [Scanner]);

    [Fact]
    public async Task New_players_have_to_craft_their_scanner_and_put_it_on()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using (WorldClient before = _server.EnterWorld(visit))
        {
            Islander islander = new(before);
            Assert.Equal([Scanner], new Scholar(before).LearnedSchematics);
            Assert.Equal(EveryToolButTheScanner, ToolsOf(before, islander.Entity));

            int item = islander.ItemsIn(islander.Entity).Single(item => item.itemTypeId == Scanner).itemId;
            before.Send(islander.Entity, new InventoryModificationState.Update().AddEquipTool(new EquipTool(item)));
            before.WaitUntil(() => ToolsOf(before, islander.Entity) == EveryTool, "the scanner");

            Assert.DoesNotContain(islander.ItemsIn(islander.Entity), carried => carried.itemTypeId == Scanner);
        }

        using WorldClient after = _server.EnterWorld(visit);

        Assert.Equal(EveryTool, ToolsOf(after, after.WaitForEntity("Traveller")));
    }

    [Fact]
    public async Task The_client_remembers_its_hints_but_cannot_give_itself_powers()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using (WorldClient before = _server.EnterWorld(visit))
        {
            EntityId player = before.WaitForEntity("Traveller");
            before.WaitForAuthority<PlayerPropertiesClientState>(player);
            before.Send(player, new PlayerPropertiesClientState.Update()
                .AddSaveProperty(new SaveProperty("superUser", "true"))
                .AddSaveProperty(new SaveProperty("Tutorial_StartGracePeriod", "120")));
            before.WaitUntil(() => PropertiesOf(before, player).ContainsKey("Tutorial_StartGracePeriod"), "the note");
        }

        using WorldClient after = _server.EnterWorld(visit);
        Improbable.Collections.Map<string, string> properties = PropertiesOf(after, after.WaitForEntity("Traveller"));

        Assert.Equal("120", properties["Tutorial_StartGracePeriod"]);
        Assert.Equal("[]", properties["alreadyScannedDatabanks"]);
        Assert.False(properties.ContainsKey("superUser"));
    }

    public void Dispose() => _server.Dispose();

    private static int ToolsOf(WorldClient client, EntityId player) =>
        ((ToolState.Data)client.WaitForComponent<ToolState>(player)).Value.unlockedTools;

    private static Improbable.Collections.Map<string, string> PropertiesOf(WorldClient client, EntityId player) =>
        ((PlayerPropertiesState.Data)client.WaitForComponent<PlayerPropertiesState>(player)).Value.properties;
}
