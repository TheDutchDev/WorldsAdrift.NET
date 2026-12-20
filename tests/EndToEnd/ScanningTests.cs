using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Bossa.Travellers.World;
using Improbable;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

public sealed class ScanningTests : IDisposable
{
    private readonly RunningServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task Scanning_a_databank_gives_knowledge()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity("Traveller");
        client.WaitForAuthority<ScannerToolPlayerState>(player);
        EntityId databank = client.WaitForEntity("DataBank_001");
        Assert.Equal(client.WaitForEntity("949069116@Island"), RuinOf(client, databank).relativeToIsland.Value);
        KnowledgeGainScanResponse? answer = null;
        client.OnUpdate<KnowledgeServerState>(update =>
            answer = ((KnowledgeServerState.Update)update).knowledgeGainScanResponse.Cast<KnowledgeGainScanResponse?>().FirstOrDefault() ?? answer);

        client.Send(player, new ScannerToolPlayerState.Update().AddScanEntityEvent(
            new ScanEntityEvent(databank, new Coordinates(0, 0, 0), string.Empty)));
        client.WaitUntil(() => answer is not null, "the result of the scan");

        Assert.Equal(RunningServer.KnowledgePerDatabank, answer!.Value.knowledgeGained);
        Assert.Contains("\"title\"", answer.Value.scanData);
        Assert.Contains($"\"ScannableRuin{databank.Id}\"", PropertiesOf(client, player)["alreadyScannedDatabanks"]);
        Assert.Equal(RunningServer.KnowledgePerDatabank, ((KnowledgeServerState.Data)client.WaitForComponent<KnowledgeServerState>(player)).Value.knowledge);
    }

    /// <summary>The client calculates with these how far the nearest databank is. Its scripts expect the direction towards the island.</summary>
    [Fact]
    public async Task The_island_knows_its_databanks()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity("Traveller");

        var island = (IslandState.Data)client.WaitForComponent<IslandState>(client.WaitForEntity("949069116@Island"));

        Assert.Equal(5, island.Value.islandDatabanks.Count);
        Assert.Equal("[]", PropertiesOf(client, player)["alreadyScannedDatabanks"]);
    }

    private static Improbable.Collections.Map<string, string> PropertiesOf(WorldClient client, EntityId player) =>
        ((PlayerPropertiesState.Data)client.WaitForComponent<PlayerPropertiesState>(player)).Value.properties;

    private static ScannableRuinStateData RuinOf(WorldClient client, EntityId databank) =>
        ((ScannableRuinState.Data)client.WaitForComponent<ScannableRuinState>(databank)).Value;
}
