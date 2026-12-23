using System.Text.Json;
using Bossa.Travellers.Globaldata;
using Bossa.Travellers.Scanning;

namespace WorldsAdrift.EndToEnd;

public sealed class LearningTests : IDisposable
{
    private readonly RunningServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task Knowledge_buys_schematics_that_are_remembered()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using (WorldClient client = _server.EnterWorld(visit))
        {
            Scholar scholar = new(client);
            scholar.ScanDatabanks(2);

            Assert.Equal(KnowledgeUseResponseType.NodeLocked, scholar.Buy("Shipbuilding"));
            Assert.Equal(KnowledgeUseResponseType.Success, scholar.Buy("RevivalChamberInterface"));
            Assert.Equal(KnowledgeUseResponseType.Success, scholar.Buy("Shipbuilding"));
            Assert.Equal(KnowledgeUseResponseType.Success, scholar.Buy("EnginesRootSchematic"));
            Check(scholar);
        }

        using WorldClient returned = _server.EnterWorld(visit);
        Check(new Scholar(returned));
    }

    [Fact]
    public async Task Knowledge_makes_room_for_ciphers()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        Scholar scholar = new(client);
        scholar.ScanDatabanks(2);
        Assert.All(
            ["RevivalChamberInterface", "Shipbuilding", "EnginesRootSchematic", "EnginesRootSchematic", "EnginesRootSchematic"],
            node => Assert.Equal(KnowledgeUseResponseType.Success, scholar.Buy(node)));
        Assert.All(EnginesOf(scholar), engine => Assert.Equal(0, CipherSlotsIn(engine)));

        Assert.Equal(KnowledgeUseResponseType.Success, scholar.Buy("EngineCipherSlot1"));

        Assert.Equal(3, EnginesOf(scholar).Count);
        Assert.All(EnginesOf(scholar), engine => Assert.Equal(1, CipherSlotsIn(engine)));
    }

    /// <summary>The client only offers what it thinks the player can pay for.</summary>
    [Fact]
    public async Task The_client_knows_the_prices()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));

        var graph = (GlobalKnowledgeGraphDataState.Data)client.WaitForComponent<GlobalKnowledgeGraphDataState>(client.WaitForEntity("GlobalEntity"));
        JsonElement prices = JsonDocument.Parse(graph.Value.graphJson).RootElement;

        Assert.Equal(50, PriceIn(prices, "unlockedByDefault", "RevivalChamberInterface"));
        Assert.Equal(25, PriceIn(prices, "unlockedByOtherNodes", "Shipbuilding"));
        Assert.Empty(prices.GetProperty("unlockedByLifetimeKnowledge").GetProperty("schematics").EnumerateObject());
        Assert.Contains("Herder's Poncho", graph.Value.graphJson);
    }

    private static int PriceIn(JsonElement prices, string group, string node) =>
        prices.GetProperty(group).GetProperty(node).GetProperty("knowledgeCost").GetInt32();

    private static void Check(Scholar scholar)
    {
        Assert.Equal((2 * RunningServer.KnowledgePerDatabank) - 50 - 25 - 150, scholar.Knowledge.knowledge);
        Assert.Equal(1, scholar.Knowledge.knowledgeNodeUses["Shipbuilding"]);
        Assert.Contains("basicHelm", scholar.LearnedSchematics);

        JsonElement engine = Assert.Single(EnginesOf(scholar));
        Assert.Equal("CraftingStation", engine.GetProperty("category").GetString());
        Assert.Equal(["Body", "Head", "Prop"], engine.GetProperty("modules").EnumerateObject().Select(module => module.Name).Order());
        Assert.Equal(4, engine.GetProperty("baseStats").EnumerateObject().Count());
    }

    private static int CipherSlotsIn(JsonElement engine) => engine.GetProperty("cipherSlots").GetArrayLength();

    private static IReadOnlyList<JsonElement> EnginesOf(Scholar scholar) =>
        [.. scholar.LearnedSchematics.Where(schematic => schematic.StartsWith('{')).Select(engine => JsonDocument.Parse(engine).RootElement)];
}
